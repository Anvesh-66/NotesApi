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
    private readonly INoteRepository _noteRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<AssignRoleDto> _assignRoleValidator;
    private readonly ICurrentUser _currentUser;

    public UserService(IUserRepository userRepository, INoteRepository noteRepository, IPasswordHasher<User> passwordHasher, IValidator<CreateUserDto> createValidator, IValidator<AssignRoleDto> assignRoleValidator, ICurrentUser currentUser){
        _userRepository = userRepository;
        _noteRepository = noteRepository;
        _passwordHasher = passwordHasher;
        _createValidator = createValidator;
        _assignRoleValidator = assignRoleValidator;
        _currentUser = currentUser;
    }

    public IQueryable<UserResponseDto> Query(){
        return _userRepository.QueryInTenant<UserResponseDto>(MyTenantId());
    }

    public async Task<UserResponseDto> GetByIdAsync(Guid id, CancellationToken ct){
        //user of another company = null = 404
        return await _userRepository.GetInTenantAsync<UserResponseDto>(id, MyTenantId(), ct)
            ?? throw new NotFoundException("User with id " + id + " was not found.");
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct){
        var tenantId = MyTenantId();
        //else an admin could delete himself and maybe leave the company with no admin
        if (id == _currentUser.UserId)
        {
            throw new BusinessRuleException("You cannot delete yourself.");
        }
        var user = await _userRepository.GetInTenantWithRolesAsync(id, tenantId, ct)
            ?? throw new NotFoundException("User with id " + id + " was not found.");
        //notes -> users is Restrict, sql server would refuse anyway, this gives a clear message instead of a 500
        if (await _noteRepository.AnyByUserAsync(id, ct))
        {
            throw new ConflictException("User still has notes. Delete or move them first.");
        }
        await _userRepository.DeleteAsync(user, ct);
    }

    private Guid MyTenantId(){
        return _currentUser.TenantId ?? throw new UnauthorizedException("You are not logged in.");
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

    //replaces the user's role, a user has one role (same as when he is created)
    public async Task<UserResponseDto> AssignRoleAsync(Guid userId, AssignRoleDto dto, CancellationToken ct){
        await _assignRoleValidator.ValidateAndThrowAsync(dto, ct);
        var tenantId = _currentUser.TenantId ?? throw new UnauthorizedException("You are not logged in.");
        //else the last admin could make himself Member and nobody could manage the company anymore
        if (userId == _currentUser.UserId)
        {
            throw new BusinessRuleException("You cannot change your own role.");
        }
        //users have no query filter, so the tenant is checked here: user of another company = 404
        var user = await _userRepository.GetInTenantWithRolesAsync(userId, tenantId, ct)
            ?? throw new NotFoundException("User with id " + userId + " was not found.");
        //only roles of my company, so SuperAdmin (global) or another company's Admin are never found
        var role = await _userRepository.GetRoleAsync(tenantId, dto.Role.Trim(), ct)
            ?? throw new BusinessRuleException("Role " + dto.Role + " does not exist in your company.");

        //already has exactly this role = nothing to save (also avoids removing + adding the same key)
        if (!(user.UserRoles.Count == 1 && user.UserRoles[0].RoleId == role.Id))
        {
            //old link rows removed, ef deletes them on save, new one added
            user.UserRoles.Clear();
            user.UserRoles.Add(new UserRole { RoleId = role.Id, TenantId = tenantId });
            await _userRepository.UpdateAsync(user, ct);
        }
        //permissions are read from the db on every request, so the new role works on his very next call
        return new UserResponseDto { Id = user.Id, Name = user.Name, Email = user.Email, Role = role.Name };
    }
}
