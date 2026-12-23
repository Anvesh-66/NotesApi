namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

//roles of MY company (tenant from the jwt)
public interface IRoleService{
    //only the ones a company role is allowed to get (no tenants.manage)
    Task<List<PermissionResponseDto>> GetAssignablePermissionsAsync(CancellationToken ct);
    Task<List<RoleResponseDto>> GetAllAsync(CancellationToken ct);
    Task<RoleResponseDto> CreateAsync(CreateRoleDto dto, CancellationToken ct);
    Task<RoleResponseDto> AddPermissionAsync(int roleId, int permissionId, CancellationToken ct);
    Task RemovePermissionAsync(int roleId, int permissionId, CancellationToken ct);
}
