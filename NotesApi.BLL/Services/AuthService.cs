namespace NotesApi.BLL.Services;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.BLL.Settings;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

public class AuthService : IAuthService{
    private readonly IUserRepository _userRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<RegisterDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly JwtSettings _jwt;

    public AuthService(IUserRepository userRepository, IPermissionRepository permissionRepository, IPasswordHasher<User> passwordHasher,
        IValidator<RegisterDto> registerValidator, IValidator<LoginDto> loginValidator, IOptions<JwtSettings> jwtOptions){
        _userRepository = userRepository;
        _permissionRepository = permissionRepository;
        _passwordHasher = passwordHasher;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _jwt = jwtOptions.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct){
        await _registerValidator.ValidateAndThrowAsync(dto, ct);
        //"Sam@Mail.com " and "sam@mail.com" are the same person
        var email = dto.Email.Trim().ToLower();
        if (await _userRepository.EmailExistsAsync(email, ct))
        {
            throw new ConflictException("Email is already registered.");
        }

        //1. the new company
        var tenant = new Tenant { Name = dto.CompanyName.Trim(), CreatedAt = DateTime.UtcNow };

        //2. its two roles, the permissions are just rows, the company can change them later in the db
        var permissions = await _permissionRepository.GetAllAsync(ct);
        var adminRole = new Role { Name = "Admin", Description = "Can do everything", Tenant = tenant };
        foreach (var permission in permissions)
        {
            adminRole.RolePermissions.Add(new RolePermission { Permission = permission, Tenant = tenant });
        }
        var memberRole = new Role { Name = "Member", Description = "Can view and create notes", Tenant = tenant };
        foreach (var permission in permissions.Where(p => p.Name == "notes.view" || p.Name == "notes.create"))
        {
            memberRole.RolePermissions.Add(new RolePermission { Permission = permission, Tenant = tenant });
        }

        //3. the user, first person of the company becomes its admin
        var user = new User { Name = dto.Name.Trim(), Email = email, CreatedAt = DateTime.UtcNow, Tenant = tenant };
        //only the hash is stored, never the password itself
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
        user.UserRoles.Add(new UserRole { Role = adminRole, Tenant = tenant });

        //ef fills all the ids and TenantIds from the links above when it saves
        await _userRepository.AddWithRolesAsync(user, new List<Role> { adminRole, memberRole }, ct);

        return CreateToken(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct){
        await _loginValidator.ValidateAndThrowAsync(dto, ct);
        var user = await _userRepository.GetByEmailAsync(dto.Email.Trim().ToLower(), ct);

        //same message for "no such email" and "wrong password", else people can find out which emails exist
        if (user == null || !PasswordMatches(user, dto.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }
        return CreateToken(user);
    }

    private bool PasswordMatches(User user, string password){
        try
        {
            //hashes the typed password the same way (same salt) and compares
            return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            //seeded admin has "not-set-yet", which is not a real hash, so nobody can log in as him
            return false;
        }
    }

    private AuthResponseDto CreateToken(User user){
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        //only ids go in, anyone can read the payload so no email or name
        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),//who
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()//unique id of this token
        };
        if (user.TenantId != null)
        {
            claims["tenant_id"] = user.TenantId.Value.ToString();//which company
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expiresAt,
            Claims = claims,
            //HS256 = signature made with our secret key, change one letter of the payload and it no longer matches
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new AuthResponseDto
        {
            AccessToken = new JsonWebTokenHandler().CreateToken(descriptor),
            ExpiresAt = expiresAt
        };
    }
}
