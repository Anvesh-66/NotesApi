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
using NotesApi.BLL.Tenancy;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

public class AuthService : IAuthService{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly IValidator<ChangePasswordDto> _changePasswordValidator;
    private readonly ICurrentUser _currentUser;
    private readonly JwtSettings _jwt;

    public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, IValidator<LoginDto> loginValidator,
        IValidator<ChangePasswordDto> changePasswordValidator, ICurrentUser currentUser, IOptions<JwtSettings> jwtOptions){
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _loginValidator = loginValidator;
        _changePasswordValidator = changePasswordValidator;
        _currentUser = currentUser;
        _jwt = jwtOptions.Value;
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

    //works for everyone (super admin too), first password came from the one above, changing it is up to the user
    public async Task ChangePasswordAsync(ChangePasswordDto dto, CancellationToken ct){
        await _changePasswordValidator.ValidateAndThrowAsync(dto, ct);
        var userId = _currentUser.UserId ?? throw new UnauthorizedException("You are not logged in.");
        var user = await _userRepository.GetByIdAsync(userId, ct)
            ?? throw new UnauthorizedException("You are not logged in.");
        //a stolen token alone is not enough to take over the account, the old password is needed too
        if (!PasswordMatches(user, dto.CurrentPassword))
        {
            throw new BusinessRuleException("Current password is wrong.");
        }
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
        await _userRepository.UpdateAsync(user, ct);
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
