namespace NotesApi.Repositories;
using NotesApi.Model;

public interface ICategoryRepository{
    Task<List<Category>> GetAllAsync(CancellationToken ct);
    Task<Category?> GetByIdAsync(int id,CancellationToken ct);
    Task<Category> AddAsync(Category category,CancellationToken ct);
    Task<bool> UpdateAsync(Category category,CancellationToken ct);
    Task<bool> DeleteAsync(int id,CancellationToken ct);
}
