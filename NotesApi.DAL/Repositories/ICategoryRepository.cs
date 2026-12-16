namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface ICategoryRepository{
    Task<List<Category>> GetAllAsync(CancellationToken ct);
    //T = whatever dto the bll asks for, mapping runs inside the sql
    Task<List<T>> GetAllAsync<T>(CancellationToken ct);
    //not async: only the instructions, odata sends them later
    IQueryable<T> Query<T>();
    Task<Category?> GetByIdAsync(int id,CancellationToken ct);
    Task<Category> AddAsync(Category category,CancellationToken ct);
    Task<bool> UpdateAsync(Category category,CancellationToken ct);
    Task<bool> DeleteAsync(int id,CancellationToken ct);
}
