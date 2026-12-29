namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface IPermissionRepository{
    Task<List<Permission>> GetAllAsync(CancellationToken ct);
    //true if one of the user's roles in this tenant has this permission
    Task<bool> UserHasPermissionAsync(Guid userId, Guid tenantId, string permissionName, CancellationToken ct);
    //same but only global roles (TenantId null), for the super admin who has no tenant
    Task<bool> UserHasGlobalPermissionAsync(Guid userId, string permissionName, CancellationToken ct);
    Task<Permission?> GetByNameAsync(string name, CancellationToken ct);
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct);
}
