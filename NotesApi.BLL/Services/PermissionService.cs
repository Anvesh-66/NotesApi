namespace NotesApi.BLL.Services;
using NotesApi.BLL.Tenancy;
using NotesApi.DAL.Repositories;

public class PermissionService : IPermissionService{
    private readonly IPermissionRepository _permissionRepository;
    private readonly ICurrentUser _currentUser;

    public PermissionService(IPermissionRepository permissionRepository, ICurrentUser currentUser){
        _permissionRepository = permissionRepository;
        _currentUser = currentUser;
    }

    public async Task<bool> HasPermissionAsync(string permissionName, CancellationToken ct){
        //no token = no user = no permissions
        if (_currentUser.UserId == null)
        {
            return false;
        }
        //no tenant in the token = super admin, only his global roles count
        if (_currentUser.TenantId == null)
        {
            return await _permissionRepository.UserHasGlobalPermissionAsync(_currentUser.UserId.Value, permissionName, ct);
        }
        //asked to the db every time, so a change in RolePermissions works on the very next request
        return await _permissionRepository.UserHasPermissionAsync(_currentUser.UserId.Value, _currentUser.TenantId.Value, permissionName, ct);
    }
}
