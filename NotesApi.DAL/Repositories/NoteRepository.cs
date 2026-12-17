namespace NotesApi.DAL.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Data;
public class NoteRepository : INoteRepository{
    private readonly AppDbContext _context;

    public NoteRepository(AppDbContext context){
        _context = context;
    }

    public async Task<List<Note>> GetAllAsync(CancellationToken ct){
        return await _context.Notes.ToListAsync(ct);
    }
   public async Task<Note?> GetByIdAsync(int id, CancellationToken ct)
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
    public async Task<bool> DeleteAsync(int id, CancellationToken ct){
        var note = await _context.Notes.FindAsync(new object[] { id }, ct);
        if (note == null)
        {
            return false;
        }
        _context.Notes.Remove(note);
        await _context.SaveChangesAsync(ct);
        return true;
 }

    //Where only builds the query, ToListAsync is what sends WHERE CategoryId = ... to sql
    public async Task<List<Note>> GetByCategoryIdAsync(int categoryId, CancellationToken ct){
        return await _context.Notes.Where(n => n.CategoryId == categoryId).ToListAsync(ct);
    }
    //every Where only adds to the query, nothing runs till ToListAsync, so it all becomes ONE sql
    public async Task<List<T>> GetListAsync<T>(int? categoryId, string? search, bool includeArchived, CancellationToken ct){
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
    public IQueryable<T> Query<T>(){
        //default newest first like before, a client $orderby replaces this
        return _context.Notes
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ProjectToType<T>();
    }

    //like GetByIdAsync but gives the dto straight from sql (with the category join)
    public async Task<T?> GetByIdAsync<T>(int id, CancellationToken ct){
        return await _context.Notes
            .Where(n => n.Id == id)
            .ProjectToType<T>()
            .FirstOrDefaultAsync(ct);
    }
}
