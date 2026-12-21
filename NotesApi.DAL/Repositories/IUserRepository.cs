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
}
