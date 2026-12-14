namespace NotesApi.DAL.Repositories;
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
    public async Task<List<Note>> SearchAsync(string keyword, CancellationToken ct){
        //Contains becomes LIKE '%word%', sql server compares without case so no ToLower needed
        return await _context.Notes
            .Where(n => n.Title.Contains(keyword) || n.Content.Contains(keyword))
            .ToListAsync(ct);
    }
}
