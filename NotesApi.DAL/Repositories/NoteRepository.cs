namespace NotesApi.DAL.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Data;
using NotesApi.DAL.Models;
public class NoteRepository : INoteRepository{
    private readonly AppDbContext _context;

    public NoteRepository(AppDbContext context){
        _context = context;
    }

    public async Task<int> CountAsync(CancellationToken ct){
        return await _context.Notes.CountAsync(ct);
    }
   public async Task<Note?> GetByIdAsync(Guid id, CancellationToken ct)
   {
    //Find looks by primary key, gives null if not there. key in array so ct is not taken as a 2nd key
    return await _context.Notes.FindAsync(new object[] { id }, ct);
   }
    public async Task<Note> AddAsync(Note note, CancellationToken ct){
        _context.Notes.Add(note);//only marks it, no sql yet
        await _context.SaveChangesAsync(ct);//INSERT goes here
        //id and RowVersion are filled by sql server after save
        return note;
    }
    public async Task<bool> UpdateAsync(Note note, CancellationToken ct){
        //false if that id is not in the table
        if (!await _context.Notes.AnyAsync(n => n.Id == note.Id, ct))
        {
            return false;
        }
        _context.Notes.Update(note);
        //concurrency: ef checks WHERE RowVersion = OriginalValue, and OriginalValue is what it loaded from the db.
        //set it to the version the client had (note.RowVersion), else an old copy would still overwrite
        _context.Entry(note).Property(n => n.RowVersion).OriginalValue = note.RowVersion;
        //0 rows updated (version changed) -> ef throws DbUpdateConcurrencyException, service turns it into 409
        await _context.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct){
        var note = await _context.Notes.FindAsync(new object[] { id }, ct);
        if (note == null)
        {
            return false;
        }
        _context.Notes.Remove(note);
        await _context.SaveChangesAsync(ct);
        return true;
 }

    //only yes/no, the notes themselves are never loaded
    public async Task<bool> AnyInCategoryAsync(Guid categoryId, CancellationToken ct){
        return await _context.Notes.AnyAsync(n => n.CategoryId == categoryId, ct);
    }

    //query filter = only my company. archived notes count too, they were still created that month
    public async Task<List<MonthlyNoteCount>> CountPerMonthAsync(CancellationToken ct){
        return await _context.Notes
            .GroupBy(n => new { n.CreatedAt.Year, n.CreatedAt.Month })
            .Select(g => new MonthlyNoteCount { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
            .OrderBy(m => m.Year)
            .ThenBy(m => m.Month)
            .ToListAsync(ct);
    }

    public async Task<bool> AnyByUserAsync(Guid userId, CancellationToken ct){
        return await _context.Notes.AnyAsync(n => n.CreatedByUserId == userId, ct);
    }
    //every Where only adds to the query, nothing runs till ToListAsync, so it all becomes ONE sql
    public async Task<List<T>> GetListAsync<T>(Guid? categoryId, string? search, bool includeArchived, CancellationToken ct){
        var query = _context.Notes.AsQueryable();
        if (!includeArchived)
        {
            query = query.Where(n => !n.IsArchived);
        }
        if (categoryId != null)
        {
            query = query.Where(n => n.CategoryId == categoryId.Value);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            //Contains becomes LIKE '%word%', sql server compares without case so no ToLower needed
            query = query.Where(n => n.Title.Contains(search) || n.Content.Contains(search));
        }
        //newest first, same id rule as before when two have same time
        //ProjectToType last: after it the query is about dtos, not entities anymore
        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ProjectToType<T>()
            .ToListAsync(ct);
    }

    //unfinished query on purpose (no ToListAsync), odata adds the client's $filter etc. before it runs
    public IQueryable<T> Query<T>(bool includeArchived){
        var query = _context.Notes.AsQueryable();
        //archived ones are hidden unless the client asks for them
        if (!includeArchived)
        {
            query = query.Where(n => !n.IsArchived);
        }
        //default newest first like before, a client $orderby replaces this
        return query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ProjectToType<T>();
    }

    //like GetByIdAsync but gives the dto straight from sql (with the category join)
    public async Task<T?> GetByIdAsync<T>(Guid id, CancellationToken ct){
        return await _context.Notes
            .Where(n => n.Id == id)
            .ProjectToType<T>()
            .FirstOrDefaultAsync(ct);
    }
}
