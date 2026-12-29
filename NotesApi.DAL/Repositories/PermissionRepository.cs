namespace NotesApi.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
using NotesApi.DAL.Entities;

public class PermissionRepository : IPermissionRepository{
    private readonly AppDbContext _context;
    public PermissionRepository(AppDbContext context)
    {
        _context = context;
    }

    //the fixed list (notes.view, notes.create ...), same for every tenant
    public async Task<List<Permission>> GetAllAsync(CancellationToken ct){
        return await _context.Permissions.ToListAsync(ct);
    }

    //follows the links: user -> UserRoles -> Role -> RolePermissions -> Permission
    //every step is limited to the tenant from the jwt, so a role of another company never counts
    public async Task<bool> UserHasPermissionAsync(Guid userId, Guid tenantId, string permissionName, CancellationToken ct){
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId && ur.TenantId == tenantId)
            .SelectMany(ur => ur.Role.RolePermissions)
            .AnyAsync(rp => rp.TenantId == tenantId && rp.Permission.Name == permissionName, ct);
    }

    //separate method on purpose: a tenant user never matches global rows and the super admin never matches tenant rows
    public async Task<bool> UserHasGlobalPermissionAsync(Guid userId, string permissionName, CancellationToken ct){
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId && ur.TenantId == null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .AnyAsync(rp => rp.TenantId == null && rp.Permission.Name == permissionName, ct);
    }

    public async Task<Permission?> GetByNameAsync(string name, CancellationToken ct){
        return await _context.Permissions.FirstOrDefaultAsync(p => p.Name == name, ct);
    }

    public async Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct){
        return await _context.Permissions.FindAsync(new object[] { id }, ct);
    }
}
