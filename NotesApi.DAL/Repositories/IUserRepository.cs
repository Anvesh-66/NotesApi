namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface IUserRepository{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    //register: new tenant + its roles + the user, all in one save
    Task AddWithRolesAsync(User user, List<Role> roles, CancellationToken ct);
    //role by name, only inside the given tenant (Admin of Alpha is not Admin of Beta)
    Task<Role?> GetRoleAsync(int tenantId, string roleName, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    Task<User?> GetByIdAsync(int id, CancellationToken ct);
    //users have no query filter, so the tenant check is written here by hand
    Task<User?> GetInTenantWithRolesAsync(int userId, int tenantId, CancellationToken ct);
    //startup seeder: is there already someone with TenantId null
    Task<bool> GlobalAdminExistsAsync(CancellationToken ct);
    //saves changes on a user that was loaded from here (password, roles)
    Task UpdateAsync(User user, CancellationToken ct);
    //users of one company only, the tenant Where is written by hand (no query filter on users)
    IQueryable<T> QueryInTenant<T>(int tenantId);
    Task<T?> GetInTenantAsync<T>(int userId, int tenantId, CancellationToken ct);
    Task DeleteAsync(User user, CancellationToken ct);
}
