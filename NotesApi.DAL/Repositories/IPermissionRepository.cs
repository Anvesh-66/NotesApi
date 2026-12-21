namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface IPermissionRepository{
    Task<List<Permission>> GetAllAsync(CancellationToken ct);
    //true if one of the user's roles in this tenant has this permission
    Task<bool> UserHasPermissionAsync(int userId, int tenantId, string permissionName, CancellationToken ct);
}
