namespace NotesApi.BLL.Services;
using FluentValidation;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.BLL.Security;
using NotesApi.BLL.Tenancy;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

public class RoleService : IRoleService{
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IValidator<CreateRoleDto> _createValidator;
    private readonly ICurrentUser _currentUser;

    public RoleService(IRoleRepository roleRepository, IPermissionRepository permissionRepository, IValidator<CreateRoleDto> createValidator, ICurrentUser currentUser){
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _createValidator = createValidator;
        _currentUser = currentUser;
    }

    public async Task<List<PermissionResponseDto>> GetAssignablePermissionsAsync(CancellationToken ct){
        //tenants.manage is not in TenantAdmin, so a company admin never even sees it
        var permissions = await _permissionRepository.GetAllAsync(ct);
        return permissions
            .Where(p => PermissionNames.TenantAdmin.Contains(p.Name))
            .OrderBy(p => p.Id)
            .Select(p => new PermissionResponseDto { Id = p.Id, Name = p.Name, Description = p.Description })
            .ToList();
    }

    public async Task<List<RoleResponseDto>> GetAllAsync(CancellationToken ct){
        var roles = await _roleRepository.GetAllWithPermissionsAsync(MyTenantId(), ct);
        return roles.Select(ToDto).ToList();
    }

    public async Task<RoleResponseDto> CreateAsync(CreateRoleDto dto, CancellationToken ct){
        await _createValidator.ValidateAndThrowAsync(dto, ct);
        var tenantId = MyTenantId();
        var name = dto.Name.Trim();
        //unique per company, two companies can both have "Editor"
        if (await _roleRepository.NameExistsAsync(tenantId, name, ct))
        {
            throw new ConflictException("Role " + name + " already exists.");
        }
        //roles are not ITenantOwned so dbcontext does not stamp them, TenantId is set here (from the jwt)
        var role = new Role { TenantId = tenantId, Name = name, Description = dto.Description?.Trim() };
        await _roleRepository.AddAsync(role, ct);
        return ToDto(role);
    }

    public async Task<RoleResponseDto> AddPermissionAsync(Guid roleId, Guid permissionId, CancellationToken ct){
        var tenantId = MyTenantId();
        var role = await FindRoleAsync(roleId, tenantId, ct);
        var permission = await _permissionRepository.GetByIdAsync(permissionId, ct);
        //the important check: tenants.manage can never be given to a company role, else the admin would be global
        if (permission == null || !PermissionNames.TenantAdmin.Contains(permission.Name))
        {
            throw new BusinessRuleException("Permission with id " + permissionId + " cannot be given to a role.");
        }
        //already there = nothing to do, same result as adding it
        if (!role.RolePermissions.Any(rp => rp.PermissionId == permissionId))
        {
            role.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id, Permission = permission, TenantId = tenantId });
            await _roleRepository.UpdateAsync(role, ct);
        }
        return ToDto(role);
    }

    public async Task RemovePermissionAsync(Guid roleId, Guid permissionId, CancellationToken ct){
        var tenantId = MyTenantId();
        //else the admin could take users.manage from his own role and nobody could manage the company anymore
        if (await _roleRepository.UserHasRoleAsync(_currentUser.UserId!.Value, roleId, ct))
        {
            throw new BusinessRuleException("You cannot remove permissions from your own role.");
        }
        var role = await FindRoleAsync(roleId, tenantId, ct);
        var link = role.RolePermissions.FirstOrDefault(rp => rp.PermissionId == permissionId)
            ?? throw new NotFoundException("Role " + role.Name + " does not have permission with id " + permissionId + ".");
        //removed from the list = ef deletes the row on save
        role.RolePermissions.Remove(link);
        await _roleRepository.UpdateAsync(role, ct);
        //no cache anywhere, permissions are read from the db every request, so it works on the very next call
    }

    private async Task<Role> FindRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct){
        return await _roleRepository.GetWithPermissionsAsync(roleId, tenantId, ct)
            ?? throw new NotFoundException("Role with id " + roleId + " was not found.");
    }

    private Guid MyTenantId(){
        return _currentUser.TenantId ?? throw new UnauthorizedException("You are not logged in.");
    }

    private static RoleResponseDto ToDto(Role role){
        return new RoleResponseDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            Permissions = role.RolePermissions.Select(rp => rp.Permission.Name).OrderBy(n => n).ToList()
        };
    }
}
