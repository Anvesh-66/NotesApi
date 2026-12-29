SET QUOTED_IDENTIFIER ON;
GO
USE [NotesApiDb];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @email nvarchar(256) = N'superadmin@example.test';
IF EXISTS (SELECT 1 FROM dbo.Users WHERE TenantId IS NULL)
BEGIN
    PRINT 'Global user already exists. No changes made.';
    RETURN;
END;
DECLARE @permission uniqueidentifier = (SELECT Id FROM dbo.Permissions WHERE Name = N'tenants.manage');
IF @permission IS NULL THROW 50001, 'Apply 01_Schema.sql first.', 1;

-- Exactly 32 ASCII bytes, generated independently for each installation.
DECLARE @password varchar(32) = CONVERT(varchar(32), CRYPT_GEN_RANDOM(16), 2);
DECLARE @salt binary(16) = CRYPT_GEN_RANDOM(16);
-- Identity V3 uses PBKDF2-HMAC-SHA512. Pad the key to 128 bytes.
DECLARE @key binary(128) = CONVERT(varbinary(32),@password);
DECLARE @ipad varbinary(128) = 0x, @opad varbinary(128) = 0x, @pos int = 1;
WHILE @pos <= 128
BEGIN
    DECLARE @byte int = CONVERT(int,SUBSTRING(@key,@pos,1));
    SET @ipad = @ipad + CONVERT(binary(1), @byte ^ 54);
    SET @opad = @opad + CONVERT(binary(1), @byte ^ 92);
    SET @pos += 1;
END;
-- One PBKDF2 block. Accumulate the first 32 bytes in four 8-byte chunks.
DECLARE @u varbinary(64) = @salt + 0x00000001, @i int = 0;
DECLARE @a bigint = 0, @b bigint = 0, @c bigint = 0, @d bigint = 0;
WHILE @i < 100000
BEGIN
    SET @u = HASHBYTES('SHA2_512', @opad + HASHBYTES('SHA2_512', @ipad + @u));
    SELECT @a = @a ^ CONVERT(bigint,SUBSTRING(@u,1,8)),
           @b = @b ^ CONVERT(bigint,SUBSTRING(@u,9,8)),
           @c = @c ^ CONVERT(bigint,SUBSTRING(@u,17,8)),
           @d = @d ^ CONVERT(bigint,SUBSTRING(@u,25,8));
    SET @i += 1;
END;
-- Version 1, PRF 2, 100000 iterations, 16-byte salt, all big-endian.
DECLARE @payload varbinary(61) = 0x0100000002000186A000000010 + @salt
    + CONVERT(binary(8),@a) + CONVERT(binary(8),@b)
    + CONVERT(binary(8),@c) + CONVERT(binary(8),@d);
DECLARE @hash varchar(84) = CAST('' AS xml).value('xs:base64Binary(sql:variable("@payload"))','varchar(84)');

BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE TenantId IS NULL)
BEGIN
    ROLLBACK;
    PRINT 'Global user already exists. No changes made.';
    RETURN;
END;
DECLARE @role uniqueidentifier = NEWID(), @user uniqueidentifier = NEWID();
INSERT dbo.Roles (Id, TenantId, Name, Description)
VALUES (@role, NULL, N'SuperAdmin', N'Creates companies and their admins');
INSERT dbo.Users (Id, TenantId, Name, Email, PasswordHash, CreatedAt)
VALUES (@user, NULL, N'Super Admin', LOWER(TRIM(@email)), @hash, SYSUTCDATETIME());
INSERT dbo.UserRoles (UserId, RoleId, TenantId) VALUES (@user, @role, NULL);
INSERT dbo.RolePermissions (RoleId, PermissionId, TenantId) VALUES (@role, @permission, NULL);
COMMIT;
SELECT LOWER(TRIM(@email)) AS Email, @password AS InitialPassword;
GO
