namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface INoteRepository{
    Task<List<Note>> GetAllAsync(CancellationToken ct);
    Task<Note?> GetByIdAsync(int id, CancellationToken ct);
    Task<Note> AddAsync(Note note, CancellationToken ct);
    Task<bool> UpdateAsync(Note note, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    Task<List<Note>> GetByCategoryIdAsync(int categoryId, CancellationToken ct);
    //T = whatever dto the bll asks for, filters + sorting + mapping all go in one sql query
    Task<List<T>> GetListAsync<T>(int? categoryId, string? search, bool includeArchived, CancellationToken ct);
    Task<T?> GetByIdAsync<T>(int id, CancellationToken ct);
    //not async: it only gives back the instructions, nothing is sent to the db here
    IQueryable<T> Query<T>();
}
