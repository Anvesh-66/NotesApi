namespace NotesApi.BLL.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.BLL.Tenancy;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

public class UserService : IUserService{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly ICurrentUser _currentUser;

    public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, IValidator<CreateUserDto> createValidator, ICurrentUser currentUser){
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _createValidator = createValidator;
        _currentUser = currentUser;
    }

    //admin adds a colleague to HIS company
    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct){
        await _createValidator.ValidateAndThrowAsync(dto, ct);
        var tenantId = _currentUser.TenantId ?? throw new UnauthorizedException("You are not logged in.");

        var email = dto.Email.Trim().ToLower();
        if (await _userRepository.EmailExistsAsync(email, ct))
        {
            throw new ConflictException("Email is already registered.");
        }
        //role is looked up only inside my own company, so "Admin" can never mean another company's admin role
        var role = await _userRepository.GetRoleAsync(tenantId, dto.Role.Trim(), ct);
        if (role == null)
        {
            throw new BusinessRuleException("Role " + dto.Role + " does not exist in your company.");
        }

        var user = new User { Name = dto.Name.Trim(), Email = email, CreatedAt = DateTime.UtcNow, TenantId = tenantId };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
        user.UserRoles.Add(new UserRole { RoleId = role.Id, TenantId = tenantId });
        await _userRepository.AddAsync(user, ct);

        return new UserResponseDto { Id = user.Id, Name = user.Name, Email = user.Email, Role = role.Name };
    }
}
