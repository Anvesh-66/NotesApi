namespace NotesApi.BLL.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.BLL.Security;
using NotesApi.BLL.Tenancy;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

//only the super admin gets here (tenants.manage policy on the controller)
public class TenantService : ITenantService{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<CreateTenantDto> _createValidator;
    private readonly IValidator<UpdateTenantDto> _updateValidator;
    private readonly ICurrentUser _currentUser;

    public TenantService(ITenantRepository tenantRepository, IUserRepository userRepository, IPermissionRepository permissionRepository, IPasswordHasher<User> passwordHasher,
        IValidator<CreateTenantDto> createValidator, IValidator<UpdateTenantDto> updateValidator, ICurrentUser currentUser){
        _tenantRepository = tenantRepository;
        _userRepository = userRepository;
        _permissionRepository = permissionRepository;
        _passwordHasher = passwordHasher;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _currentUser = currentUser;
    }

    public async Task<TenantResponseDto> CreateAsync(CreateTenantDto dto, CancellationToken ct){
        await _createValidator.ValidateAndThrowAsync(dto, ct);
        //"Sam@Mail.com " and "sam@mail.com" are the same person
        var email = dto.AdminEmail.Trim().ToLower();
        if (await _userRepository.EmailExistsAsync(email, ct))
        {
            throw new ConflictException("Email is already registered.");
        }

        //1. the new company
        var tenant = new Tenant { Name = dto.CompanyName.Trim(), CreatedAt = DateTime.UtcNow };

        //2. its two roles, permissions picked from the fixed lists, never "all of them" (tenants.manage must stay global)
        var permissions = await _permissionRepository.GetAllAsync(ct);
        var adminRole = new Role { Name = "Admin", Description = "Can do everything in the company", Tenant = tenant };
        foreach (var permission in permissions.Where(p => PermissionNames.TenantAdmin.Contains(p.Name)))
        {
            adminRole.RolePermissions.Add(new RolePermission { Permission = permission, Tenant = tenant });
        }
        var memberRole = new Role { Name = "Member", Description = "Can view and create notes", Tenant = tenant };
        foreach (var permission in permissions.Where(p => PermissionNames.TenantMember.Contains(p.Name)))
        {
            memberRole.RolePermissions.Add(new RolePermission { Permission = permission, Tenant = tenant });
        }

        //3. the company's first admin, password given by the super admin, admin can change it with PUT /auth/password
        var admin = new User { Name = dto.AdminName.Trim(), Email = email, CreatedAt = DateTime.UtcNow, Tenant = tenant };
        admin.PasswordHash = _passwordHasher.HashPassword(admin, dto.AdminPassword);
        admin.UserRoles.Add(new UserRole { Role = adminRole, Tenant = tenant });

        //ef fills all the ids and TenantIds from the links above, one save = all or nothing
        await _userRepository.AddWithRolesAsync(admin, new List<Role> { adminRole, memberRole }, ct);

        return new TenantResponseDto { Id = tenant.Id, Name = tenant.Name, CreatedAt = tenant.CreatedAt, AdminUserId = admin.Id, AdminEmail = admin.Email };
    }

    public IQueryable<TenantSummaryDto> Query(){
        return _tenantRepository.Query<TenantSummaryDto>();
    }

    //read only on purpose, the super admin can look at a company's notes but not change them
    public async Task<IQueryable<NoteResponseDto>> QueryNotesAsync(Guid tenantId, CancellationToken ct){
        await EnsureTenantExistsAsync(tenantId, ct);
        return _tenantRepository.QueryNotes<NoteResponseDto>(tenantId);
    }

    public async Task<IQueryable<UserResponseDto>> QueryUsersAsync(Guid tenantId, CancellationToken ct){
        await EnsureTenantExistsAsync(tenantId, ct);
        return _tenantRepository.QueryUsers<UserResponseDto>(tenantId);
    }

    public async Task<TenantSummaryDto> GetByIdAsync(Guid id, CancellationToken ct){
        return await _tenantRepository.GetByIdAsync<TenantSummaryDto>(id, ct)
            ?? throw new NotFoundException("Tenant with id " + id + " was not found.");
    }

    public async Task<IQueryable<CategorySummaryDto>> QueryCategoriesAsync(Guid tenantId, CancellationToken ct){
        await EnsureTenantExistsAsync(tenantId, ct);
        return _tenantRepository.QueryCategories<CategorySummaryDto>(tenantId);
    }

    //tenant id from the jwt, never from the url, so nobody can read another company's details here
    public async Task<TenantSummaryDto> GetMineAsync(CancellationToken ct){
        var tenantId = MyTenantId();
        return await _tenantRepository.GetByIdAsync<TenantSummaryDto>(tenantId, ct)
            ?? throw new NotFoundException("Tenant with id " + tenantId + " was not found.");
    }

    public async Task<TenantSummaryDto> UpdateMineAsync(UpdateTenantDto dto, CancellationToken ct){
        await _updateValidator.ValidateAndThrowAsync(dto, ct);
        var tenantId = MyTenantId();
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant with id " + tenantId + " was not found.");
        tenant.Name = dto.Name.Trim();
        await _tenantRepository.UpdateAsync(tenant, ct);
        return await GetMineAsync(ct);
    }

    //super admin has no company, so /tenant means nothing for him
    private Guid MyTenantId(){
        return _currentUser.TenantId ?? throw new BusinessRuleException("You do not belong to a company. Use /tenants/{id} instead.");
    }

    //else a wrong id would just give an empty list and look like a company with no data
    private async Task EnsureTenantExistsAsync(Guid tenantId, CancellationToken ct){
        if (!await _tenantRepository.ExistsAsync(tenantId, ct))
        {
            throw new NotFoundException("Tenant with id " + tenantId + " was not found.");
        }
    }
}
