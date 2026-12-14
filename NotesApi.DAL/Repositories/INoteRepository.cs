namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface INoteRepository{
    Task<List<Note>> GetAllAsync(CancellationToken ct);
    Task<Note?> GetByIdAsync(int id, CancellationToken ct);
    Task<Note> AddAsync(Note note, CancellationToken ct);
    Task<bool> UpdateAsync(Note note, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    Task<List<Note>> GetByCategoryIdAsync(int categoryId, CancellationToken ct);
    Task<List<Note>> SearchAsync(string keyword, CancellationToken ct);
}
