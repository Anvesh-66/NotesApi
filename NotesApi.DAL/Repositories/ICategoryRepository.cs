namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface ICategoryRepository{
    //EXISTS in sql, query filter keeps it inside my company
    //exceptId = on rename the category itself does not count ("work" -> "Work" is fine)
    Task<bool> NameExistsAsync(string name, Guid? exceptId, CancellationToken ct);
    Task<T?> GetByIdAsync<T>(Guid id, CancellationToken ct);
    //T = whatever dto the bll asks for, mapping runs inside the sql
    Task<List<T>> GetAllAsync<T>(CancellationToken ct);
    //not async: only the instructions, odata sends them later
    IQueryable<T> Query<T>();
    Task<Category?> GetByIdAsync(Guid id,CancellationToken ct);
    Task<Category> AddAsync(Category category,CancellationToken ct);
    Task<bool> UpdateAsync(Category category,CancellationToken ct);
    Task<bool> DeleteAsync(Guid id,CancellationToken ct);
}
