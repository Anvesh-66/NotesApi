namespace NotesApi.Repositories;
using NotesApi.Model;
using NotesApi.Data;
public class CategoryRepository : ICategoryRepository{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }
     public List<Category> GetAll(){
        return _context.Categories.ToList();
    }
    public Category? GetById(int id){
     //Find looks by primary key, gives null if not there
        return _context.Categories.Find(id);
    }
    public Category Add(Category category)
    {
        _context.Categories.Add(category);
                _context.SaveChanges();
        //id is filled by sql server after save
        return category;

    }
    public bool Update(Category category){
        //false if that id is not in the table
        if (!_context.Categories.Any(c => c.Id == category.Id))
        {
            return false;
        }
        _context.Categories.Update(category);
        _context.SaveChanges();
        return true;
    }
        public bool Delete(int id){
        var category = _context.Categories.Find(id);
        if (category == null)
        {
            return false;
        }
        _context.Categories.Remove(category);
        _context.SaveChanges();
        return true;
    }
}
