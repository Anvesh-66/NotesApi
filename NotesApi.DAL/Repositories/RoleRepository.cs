namespace NotesApi.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
using NotesApi.DAL.Entities;
public class RoleRepository : IRoleRepository{
    private readonly AppDbContext _context;

    public RoleRepository(AppDbContext context){
        _context = context;
    }

    public async Task<List<Role>> GetAllWithPermissionsAsync(Guid tenantId, CancellationToken ct){
        //only reading, so no tracking. Include = the permission names come in the same sql (joins)
        return await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Id)
            .ToListAsync(ct);
    }

    public async Task<Role?> GetWithPermissionsAsync(Guid roleId, Guid tenantId, CancellationToken ct){
        //role of another company (or a global role) = null = 404
        return await _context.Roles
            .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == tenantId, ct);
    }

    public async Task<bool> NameExistsAsync(Guid tenantId, string name, CancellationToken ct){
        //sql server ignores case, "admin" finds "Admin"
        return await _context.Roles.AnyAsync(r => r.TenantId == tenantId && r.Name == name, ct);
    }

    public async Task<bool> UserHasRoleAsync(Guid userId, Guid roleId, CancellationToken ct){
        return await _context.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId, ct);
    }

    public async Task AddAsync(Role role, CancellationToken ct){
        _context.Roles.Add(role);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Role role, CancellationToken ct){
        //role is tracked, added RolePermissions become INSERTs and removed ones DELETEs
        await _context.SaveChangesAsync(ct);
    }
}
