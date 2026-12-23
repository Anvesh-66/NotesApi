namespace NotesApi.DAL.Repositories;
using Mapster;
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

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct){
        return await _context.Users.FindAsync(new object[] { id }, ct);
    }

    public async Task<User?> GetInTenantWithRolesAsync(int userId, int tenantId, CancellationToken ct){
        //user of another company = null = 404, same as notes
        return await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == userId && u.TenantId == tenantId, ct);
    }

    public async Task<bool> GlobalAdminExistsAsync(CancellationToken ct){
        return await _context.Users.AnyAsync(u => u.TenantId == null, ct);
    }

    public IQueryable<T> QueryInTenant<T>(int tenantId){
        return _context.Users
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.Id)
            .ProjectToType<T>();
    }

    public async Task<T?> GetInTenantAsync<T>(int userId, int tenantId, CancellationToken ct){
        return await _context.Users
            .Where(u => u.Id == userId && u.TenantId == tenantId)
            .ProjectToType<T>()
            .FirstOrDefaultAsync(ct);
    }

    public async Task DeleteAsync(User user, CancellationToken ct){
        //his UserRoles rows go too (cascade), his notes would block it (restrict), so the service checks that first
        _context.Users.Remove(user);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct){
        //user is already tracked (loaded in this request), ef sees what changed and only updates that
        await _context.SaveChangesAsync(ct);
    }
}
