namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface IUserRepository{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    //register: new tenant + its roles + the user, all in one save
    Task AddWithRolesAsync(User user, List<Role> roles, CancellationToken ct);
}
