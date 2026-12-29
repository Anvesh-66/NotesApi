namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

//roles have NO query filter (global roles have TenantId null), so every method takes the tenant and checks it by hand
public interface IRoleRepository{
    Task<List<Role>> GetAllWithPermissionsAsync(Guid tenantId, CancellationToken ct);
    //tracked, so permissions can be added/removed and saved
    Task<Role?> GetWithPermissionsAsync(Guid roleId, Guid tenantId, CancellationToken ct);
    Task<bool> NameExistsAsync(Guid tenantId, string name, CancellationToken ct);
    Task<bool> UserHasRoleAsync(Guid userId, Guid roleId, CancellationToken ct);
    Task AddAsync(Role role, CancellationToken ct);
    Task UpdateAsync(Role role, CancellationToken ct);
}
