namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Models;

public interface INoteRepository{
    //COUNT(*) in sql, no rows come back (query filter = only my company's notes)
    Task<int> CountAsync(CancellationToken ct);
    Task<Note?> GetByIdAsync(int id, CancellationToken ct);
    Task<Note> AddAsync(Note note, CancellationToken ct);
    Task<bool> UpdateAsync(Note note, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    //EXISTS in sql, stops at the first note it finds
    Task<bool> AnyInCategoryAsync(int categoryId, CancellationToken ct);
    //GROUP BY year, month in sql, one row per month that has notes
    Task<List<MonthlyNoteCount>> CountPerMonthAsync(CancellationToken ct);
    //did this user write any note (archived ones count too)
    Task<bool> AnyByUserAsync(int userId, CancellationToken ct);
    //T = whatever dto the bll asks for, filters + sorting + mapping all go in one sql query
    Task<List<T>> GetListAsync<T>(int? categoryId, string? search, bool includeArchived, CancellationToken ct);
    Task<T?> GetByIdAsync<T>(int id, CancellationToken ct);
    //not async: it only gives back the instructions, nothing is sent to the db here
    IQueryable<T> Query<T>(bool includeArchived);
}
