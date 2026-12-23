namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

//the ONLY place allowed to look past the tenant query filter (super admin endpoints)
//+ the company's own details (GET/PUT /tenant)
public interface ITenantRepository{
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<T?> GetByIdAsync<T>(int id, CancellationToken ct);
    //tracked entity, for rename
    Task<Tenant?> GetByIdAsync(int id, CancellationToken ct);
    Task UpdateAsync(Tenant tenant, CancellationToken ct);
    //not async: only the instructions, odata sends them later
    IQueryable<T> Query<T>();
    IQueryable<T> QueryNotes<T>(int tenantId);
    IQueryable<T> QueryCategories<T>(int tenantId);
    IQueryable<T> QueryUsers<T>(int tenantId);
}
