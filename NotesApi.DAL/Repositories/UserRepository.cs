namespace NotesApi.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
using NotesApi.DAL.Entities;

public class UserRepository : IUserRepository{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct){
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct){
        return await _context.Users.AnyAsync(u => u.Email == email, ct);
    }

    public async Task AddWithRolesAsync(User user, List<Role> roles, CancellationToken ct){
        //adding the user also adds everything hanging off it (tenant, its UserRoles)
        //roles added too because Member is not linked to the user, else it would be skipped
        _context.Roles.AddRange(roles);
        _context.Users.Add(user);
        //one save = one transaction, if anything fails nothing is saved
        await _context.SaveChangesAsync(ct);
    }

    public async Task<Role?> GetRoleAsync(int tenantId, string roleName, CancellationToken ct){
        return await _context.Roles.FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Name == roleName, ct);
    }

    public async Task AddAsync(User user, CancellationToken ct){
        //user + its UserRoles in one save
        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);
    }
}
