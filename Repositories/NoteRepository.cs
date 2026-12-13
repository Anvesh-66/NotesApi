namespace NotesApi.Repositories;
using NotesApi.Model;
using NotesApi.Data;
public class NoteRepository : INoteRepository{
    private readonly AppDbContext _context;

    public NoteRepository(AppDbContext context){
        _context = context;
    }

    public List<Note> GetAll(){
        return _context.Notes.ToList();
    }
   public Note? GetById(int id)
   {
    //Find looks by primary key, gives null if not there
    return _context.Notes.Find(id);
   }
    public Note Add(Note note){
        _context.Notes.Add(note);
        _context.SaveChanges();
        //id and RowVersion are filled by sql server after save
        return note;
    }
    public bool Update(Note note){
        //false if that id is not in the table
        if (!_context.Notes.Any(n => n.Id == note.Id))
        {
            return false;
        }
        _context.Notes.Update(note);
        _context.SaveChanges();
        return true;
    }
    public bool Delete(int id){
        var note = _context.Notes.Find(id);
        if (note == null)
        {
            return false;
        }
        _context.Notes.Remove(note);
        _context.SaveChanges();
        return true;
 }

    //Where runs in sql as WHERE CategoryId = ..., not in memory
    public List<Note> GetByCategoryId(int categoryId){
        return _context.Notes.Where(n => n.CategoryId == categoryId).ToList();
    }
    public List<Note> Search(string keyword){
        //Contains becomes LIKE '%word%', sql server compares without case so no ToLower needed
        return _context.Notes
            .Where(n => n.Title.Contains(keyword) || n.Content.Contains(keyword))
            .ToList();
    }
}
