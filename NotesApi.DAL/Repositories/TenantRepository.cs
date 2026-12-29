namespace NotesApi.DAL.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
using NotesApi.DAL.Entities;
public class TenantRepository : ITenantRepository{
    private readonly AppDbContext _context;

    public TenantRepository(AppDbContext context){
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct){
        return await _context.Tenants.AnyAsync(t => t.Id == id, ct);
    }

    public async Task<T?> GetByIdAsync<T>(Guid id, CancellationToken ct){
        return await _context.Tenants
            .Where(t => t.Id == id)
            .ProjectToType<T>()
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct){
        return await _context.Tenants.FindAsync(new object[] { id }, ct);
    }

    public async Task UpdateAsync(Tenant tenant, CancellationToken ct){
        //loaded in this request so ef already tracks it, only the changed columns go in the UPDATE
        await _context.SaveChangesAsync(ct);
    }

    //tenants have no query filter, the super admin sees all of them
    public IQueryable<T> Query<T>(){
        return _context.Tenants
            .OrderBy(t => t.Id)
            .ProjectToType<T>();
    }

    public IQueryable<T> QueryNotes<T>(Guid tenantId){
        //super admin has no tenant, so the filter would be TenantId = NULL = nothing
        //IgnoreQueryFilters switches it off for the whole query (the category join too)
        //and the Where right after puts ONE tenant back. never leave this Where out
        return _context.Notes
            .IgnoreQueryFilters()
            .Where(n => n.TenantId == tenantId)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ProjectToType<T>();
    }

    //same trick as notes: filter off for the whole query (NoteCount too), then ONE tenant back in
    public IQueryable<T> QueryCategories<T>(Guid tenantId){
        return _context.Categories
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Id)
            .ProjectToType<T>();
    }

    //users have no query filter, so just the Where
    public IQueryable<T> QueryUsers<T>(Guid tenantId){
        return _context.Users
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.Id)
            .ProjectToType<T>();
    }
}
