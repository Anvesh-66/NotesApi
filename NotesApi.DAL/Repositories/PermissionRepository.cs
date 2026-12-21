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
    public async Task<bool> UserHasPermissionAsync(int userId, int tenantId, string permissionName, CancellationToken ct){
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId && ur.TenantId == tenantId)
            .SelectMany(ur => ur.Role.RolePermissions)
            .AnyAsync(rp => rp.TenantId == tenantId && rp.Permission.Name == permissionName, ct);
    }
}
