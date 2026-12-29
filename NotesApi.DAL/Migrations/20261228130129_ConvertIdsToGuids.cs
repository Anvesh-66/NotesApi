using Microsoft.EntityFrameworkCore.Migrations;

namespace NotesApi.DAL.Migrations;

public partial class ConvertIdsToGuids : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Compile each phase separately so idempotent scripts can reference the new columns.
        void Run(string sql) => migrationBuilder.Sql("EXEC(N'" + sql.Replace("'", "''") + "');");

        // Stage GUID columns alongside existing keys.
        Run("""
            ALTER TABLE [Permissions] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Tags] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Tenants] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Categories] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Categories] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [Roles] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Roles] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [Users] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Users] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [RolePermissions] ADD [NewPermissionId] uniqueidentifier NULL;
            ALTER TABLE [RolePermissions] ADD [NewRoleId] uniqueidentifier NULL;
            ALTER TABLE [RolePermissions] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [Notes] ADD [NewId] uniqueidentifier NULL;
            ALTER TABLE [Notes] ADD [NewCategoryId] uniqueidentifier NULL;
            ALTER TABLE [Notes] ADD [NewTagId] uniqueidentifier NULL;
            ALTER TABLE [Notes] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [Notes] ADD [NewCreatedByUserId] uniqueidentifier NULL;
            ALTER TABLE [UserRoles] ADD [NewRoleId] uniqueidentifier NULL;
            ALTER TABLE [UserRoles] ADD [NewTenantId] uniqueidentifier NULL;
            ALTER TABLE [UserRoles] ADD [NewUserId] uniqueidentifier NULL;
            """);

        // Keep seed IDs aligned with HasData. Assign random IDs to other rows.
        Run("""
            UPDATE [Permissions] SET [NewId] = CASE [Id]
                WHEN 1 THEN CONVERT(uniqueidentifier, '1778914e-49ed-4856-a06a-b65bf37d469e')
                WHEN 2 THEN CONVERT(uniqueidentifier, '7332f0b1-dfd2-450a-b285-8b243327a58b')
                WHEN 3 THEN CONVERT(uniqueidentifier, '4790e97e-fc4b-4013-993f-09c5a6120362')
                WHEN 4 THEN CONVERT(uniqueidentifier, 'cc26b6fb-016e-4f55-826a-8f7370e6d319')
                WHEN 5 THEN CONVERT(uniqueidentifier, 'fc54a1f6-9df6-4e41-b5c2-9411dbc02cfe')
                WHEN 6 THEN CONVERT(uniqueidentifier, 'b7b30234-25ee-4211-a0c9-6c22208f286a')
                WHEN 7 THEN CONVERT(uniqueidentifier, '532adc51-032e-4833-aeab-44e219501b78')
                ELSE NEWID() END;
            UPDATE [Tags] SET [NewId] = CASE [Id]
                WHEN 1 THEN CONVERT(uniqueidentifier, 'f6e768b2-62eb-48c2-8423-03e8f901296c')
                WHEN 2 THEN CONVERT(uniqueidentifier, '92c68a43-9964-4cb0-8b83-a601fb7ac822')
                WHEN 3 THEN CONVERT(uniqueidentifier, '1e8b8cc4-cb78-48e4-aa1a-c027b053f410')
                ELSE NEWID() END;
            UPDATE [Tenants] SET [NewId] = CASE [Id]
                WHEN 1 THEN CONVERT(uniqueidentifier, 'a28b4924-1c77-4161-91f8-97c6af07ad97')
                ELSE NEWID() END;
            UPDATE [Categories] SET [NewId] = NEWID();
            UPDATE [Roles] SET [NewId] = CASE [Id]
                WHEN 1 THEN CONVERT(uniqueidentifier, '16a01558-2942-40ee-bb31-706f1c049d0d')
                WHEN 2 THEN CONVERT(uniqueidentifier, '9d04a21b-7c6a-47a4-a7db-bca7293e4243')
                ELSE NEWID() END;
            UPDATE [Users] SET [NewId] = CASE [Id]
                WHEN 1 THEN CONVERT(uniqueidentifier, 'cc8d298b-87dc-4b75-8912-544e4fc8eee0')
                ELSE NEWID() END;
            UPDATE [Notes] SET [NewId] = NEWID();
            """);

        // Resolve every foreign key before dropping integer columns.
        Run("""
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [Categories] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [Roles] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [Users] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewPermissionId] = parent.[NewId] FROM [RolePermissions] child JOIN [Permissions] parent ON child.[PermissionId] = parent.[Id];
            UPDATE child SET [NewRoleId] = parent.[NewId] FROM [RolePermissions] child JOIN [Roles] parent ON child.[RoleId] = parent.[Id];
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [RolePermissions] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewCategoryId] = parent.[NewId] FROM [Notes] child JOIN [Categories] parent ON child.[CategoryId] = parent.[Id];
            UPDATE child SET [NewTagId] = parent.[NewId] FROM [Notes] child JOIN [Tags] parent ON child.[TagId] = parent.[Id];
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [Notes] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewCreatedByUserId] = parent.[NewId] FROM [Notes] child JOIN [Users] parent ON child.[CreatedByUserId] = parent.[Id];
            UPDATE child SET [NewRoleId] = parent.[NewId] FROM [UserRoles] child JOIN [Roles] parent ON child.[RoleId] = parent.[Id];
            UPDATE child SET [NewTenantId] = parent.[NewId] FROM [UserRoles] child JOIN [Tenants] parent ON child.[TenantId] = parent.[Id];
            UPDATE child SET [NewUserId] = parent.[NewId] FROM [UserRoles] child JOIN [Users] parent ON child.[UserId] = parent.[Id];
            """);

        // Release dependent constraints and indexes.
        Run("""
            ALTER TABLE [Categories] DROP CONSTRAINT [FK_Categories_Tenants_TenantId];
            ALTER TABLE [Roles] DROP CONSTRAINT [FK_Roles_Tenants_TenantId];
            ALTER TABLE [Users] DROP CONSTRAINT [FK_Users_Tenants_TenantId];
            ALTER TABLE [RolePermissions] DROP CONSTRAINT [FK_RolePermissions_Permissions_PermissionId];
            ALTER TABLE [RolePermissions] DROP CONSTRAINT [FK_RolePermissions_Roles_RoleId];
            ALTER TABLE [RolePermissions] DROP CONSTRAINT [FK_RolePermissions_Tenants_TenantId];
            ALTER TABLE [Notes] DROP CONSTRAINT [FK_Notes_Categories_CategoryId];
            ALTER TABLE [Notes] DROP CONSTRAINT [FK_Notes_Tags_TagId];
            ALTER TABLE [Notes] DROP CONSTRAINT [FK_Notes_Tenants_TenantId];
            ALTER TABLE [Notes] DROP CONSTRAINT [FK_Notes_Users_CreatedByUserId];
            ALTER TABLE [UserRoles] DROP CONSTRAINT [FK_UserRoles_Roles_RoleId];
            ALTER TABLE [UserRoles] DROP CONSTRAINT [FK_UserRoles_Tenants_TenantId];
            ALTER TABLE [UserRoles] DROP CONSTRAINT [FK_UserRoles_Users_UserId];
            DROP INDEX [IX_Categories_TenantId_Name] ON [Categories];
            DROP INDEX [IX_Notes_CategoryId] ON [Notes];
            DROP INDEX [IX_Notes_CreatedByUserId] ON [Notes];
            DROP INDEX [IX_Notes_TagId] ON [Notes];
            DROP INDEX [IX_Notes_TenantId_CategoryId] ON [Notes];
            DROP INDEX [IX_Notes_TenantId_CreatedByUserId] ON [Notes];
            DROP INDEX [IX_RolePermissions_PermissionId] ON [RolePermissions];
            DROP INDEX [IX_RolePermissions_TenantId] ON [RolePermissions];
            DROP INDEX [IX_Roles_TenantId_Name] ON [Roles];
            DROP INDEX [IX_UserRoles_RoleId] ON [UserRoles];
            DROP INDEX [IX_UserRoles_TenantId] ON [UserRoles];
            DROP INDEX [IX_Users_TenantId] ON [Users];
            ALTER TABLE [Permissions] DROP CONSTRAINT [PK_Permissions];
            ALTER TABLE [Tags] DROP CONSTRAINT [PK_Tags];
            ALTER TABLE [Tenants] DROP CONSTRAINT [PK_Tenants];
            ALTER TABLE [Categories] DROP CONSTRAINT [PK_Categories];
            ALTER TABLE [Roles] DROP CONSTRAINT [PK_Roles];
            ALTER TABLE [Users] DROP CONSTRAINT [PK_Users];
            ALTER TABLE [RolePermissions] DROP CONSTRAINT [PK_RolePermissions];
            ALTER TABLE [Notes] DROP CONSTRAINT [PK_Notes];
            ALTER TABLE [UserRoles] DROP CONSTRAINT [PK_UserRoles];
            """);

        // Replace the old columns.
        Run("""
            ALTER TABLE [Permissions] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Permissions.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Tags] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Tags.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Tenants] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Tenants.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Categories] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Categories.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Categories] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.Categories.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [Roles] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Roles.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Roles] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.Roles.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [Users] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Users.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Users] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.Users.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [RolePermissions] DROP COLUMN [PermissionId];
            EXEC sp_rename 'dbo.RolePermissions.NewPermissionId', 'PermissionId', 'COLUMN';
            ALTER TABLE [RolePermissions] DROP COLUMN [RoleId];
            EXEC sp_rename 'dbo.RolePermissions.NewRoleId', 'RoleId', 'COLUMN';
            ALTER TABLE [RolePermissions] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.RolePermissions.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [Notes] DROP COLUMN [Id];
            EXEC sp_rename 'dbo.Notes.NewId', 'Id', 'COLUMN';
            ALTER TABLE [Notes] DROP COLUMN [CategoryId];
            EXEC sp_rename 'dbo.Notes.NewCategoryId', 'CategoryId', 'COLUMN';
            ALTER TABLE [Notes] DROP COLUMN [TagId];
            EXEC sp_rename 'dbo.Notes.NewTagId', 'TagId', 'COLUMN';
            ALTER TABLE [Notes] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.Notes.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [Notes] DROP COLUMN [CreatedByUserId];
            EXEC sp_rename 'dbo.Notes.NewCreatedByUserId', 'CreatedByUserId', 'COLUMN';
            ALTER TABLE [UserRoles] DROP COLUMN [RoleId];
            EXEC sp_rename 'dbo.UserRoles.NewRoleId', 'RoleId', 'COLUMN';
            ALTER TABLE [UserRoles] DROP COLUMN [TenantId];
            EXEC sp_rename 'dbo.UserRoles.NewTenantId', 'TenantId', 'COLUMN';
            ALTER TABLE [UserRoles] DROP COLUMN [UserId];
            EXEC sp_rename 'dbo.UserRoles.NewUserId', 'UserId', 'COLUMN';
            """);

        // Restore required columns, keys, delete rules and indexes.
        Run("""
            ALTER TABLE [Permissions] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Tags] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Tenants] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Categories] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Categories] ALTER COLUMN [TenantId] uniqueidentifier NOT NULL;
            ALTER TABLE [Roles] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Users] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [RolePermissions] ALTER COLUMN [PermissionId] uniqueidentifier NOT NULL;
            ALTER TABLE [RolePermissions] ALTER COLUMN [RoleId] uniqueidentifier NOT NULL;
            ALTER TABLE [Notes] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
            ALTER TABLE [Notes] ALTER COLUMN [CategoryId] uniqueidentifier NOT NULL;
            ALTER TABLE [Notes] ALTER COLUMN [TenantId] uniqueidentifier NOT NULL;
            ALTER TABLE [Notes] ALTER COLUMN [CreatedByUserId] uniqueidentifier NOT NULL;
            ALTER TABLE [UserRoles] ALTER COLUMN [RoleId] uniqueidentifier NOT NULL;
            ALTER TABLE [UserRoles] ALTER COLUMN [UserId] uniqueidentifier NOT NULL;
            """);

        Run("""
            ALTER TABLE [Permissions] ADD CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id]);
            ALTER TABLE [Tags] ADD CONSTRAINT [PK_Tags] PRIMARY KEY ([Id]);
            ALTER TABLE [Tenants] ADD CONSTRAINT [PK_Tenants] PRIMARY KEY ([Id]);
            ALTER TABLE [Categories] ADD CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]);
            ALTER TABLE [Roles] ADD CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]);
            ALTER TABLE [Users] ADD CONSTRAINT [PK_Users] PRIMARY KEY ([Id]);
            ALTER TABLE [RolePermissions] ADD CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleId], [PermissionId]);
            ALTER TABLE [Notes] ADD CONSTRAINT [PK_Notes] PRIMARY KEY ([Id]);
            ALTER TABLE [UserRoles] ADD CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]);
            ALTER TABLE [Categories] ADD CONSTRAINT [FK_Categories_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [Roles] ADD CONSTRAINT [FK_Roles_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [RolePermissions] ADD CONSTRAINT [FK_RolePermissions_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions] ([Id]) ON DELETE CASCADE;
            ALTER TABLE [RolePermissions] ADD CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;
            ALTER TABLE [RolePermissions] ADD CONSTRAINT [FK_RolePermissions_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [Notes] ADD CONSTRAINT [FK_Notes_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [Notes] ADD CONSTRAINT [FK_Notes_Tags_TagId] FOREIGN KEY ([TagId]) REFERENCES [Tags] ([Id]) ON DELETE SET NULL;
            ALTER TABLE [Notes] ADD CONSTRAINT [FK_Notes_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [Notes] ADD CONSTRAINT [FK_Notes_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;
            ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION;
            ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
            CREATE UNIQUE INDEX [IX_Categories_TenantId_Name] ON [Categories] ([TenantId], [Name]);
            CREATE INDEX [IX_Notes_CategoryId] ON [Notes] ([CategoryId]);
            CREATE INDEX [IX_Notes_CreatedByUserId] ON [Notes] ([CreatedByUserId]);
            CREATE INDEX [IX_Notes_TagId] ON [Notes] ([TagId]);
            CREATE INDEX [IX_Notes_TenantId_CategoryId] ON [Notes] ([TenantId], [CategoryId]);
            CREATE INDEX [IX_Notes_TenantId_CreatedByUserId] ON [Notes] ([TenantId], [CreatedByUserId]);
            CREATE INDEX [IX_RolePermissions_PermissionId] ON [RolePermissions] ([PermissionId]);
            CREATE INDEX [IX_RolePermissions_TenantId] ON [RolePermissions] ([TenantId]);
            CREATE UNIQUE INDEX [IX_Roles_TenantId_Name] ON [Roles] ([TenantId], [Name]) WHERE [TenantId] IS NOT NULL;
            CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
            CREATE INDEX [IX_UserRoles_TenantId] ON [UserRoles] ([TenantId]);
            CREATE INDEX [IX_Users_TenantId] ON [Users] ([TenantId]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotSupportedException("Restore a pre-migration backup to recover original integer IDs.");
    }
}
