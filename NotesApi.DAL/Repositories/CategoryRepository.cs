namespace NotesApi.DAL.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Data;
public class CategoryRepository : ICategoryRepository{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }
  public async Task<bool> NameExistsAsync(string name, Guid? exceptId, CancellationToken ct){
    //sql server compares without case by default, so "work" finds "Work", no ToLower needed
    return await _context.Categories.AnyAsync(c => c.Name == name && c.Id != exceptId, ct);
}

    //dto straight from sql, query filter = 404 for another company's category
    public async Task<T?> GetByIdAsync<T>(Guid id, CancellationToken ct){
        return await _context.Categories
            .Where(c => c.Id == id)
            .ProjectToType<T>()
            .FirstOrDefaultAsync(ct);
    }
    //unfinished query on purpose (no ToListAsync), odata adds the client's $filter etc. before it runs
    public IQueryable<T> Query<T>(){
        //default by id like before, a client $orderby replaces this
        return _context.Categories
            .OrderBy(c => c.Id)
            .ProjectToType<T>();
    }
    //dal does not know the dtos, it just projects to T using the rules the bll loaded into mapster
    public async Task<List<T>> GetAllAsync<T>(CancellationToken ct){
        return await _context.Categories
            .OrderBy(c => c.Id)
            .ProjectToType<T>()
            .ToListAsync(ct);
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct){
     //Find looks by primary key, gives null if not there
     //key goes inside an array, else ct would be taken as a 2nd key
        return await _context.Categories.FindAsync(new object[] { id }, ct);
    }
    public async Task<Category> AddAsync(Category category, CancellationToken ct)
    {
        //Add only marks it as "to insert" in memory, so no async needed here
        _context.Categories.Add(category);
        //this one actually sends the INSERT to sql server
        await _context.SaveChangesAsync(ct);
        //id is filled by sql server after save
        return category;

    }
    public async Task<bool> UpdateAsync(Category category, CancellationToken ct){
        //false if that id is not in the table
        if (!await _context.Categories.AnyAsync(c => c.Id == category.Id, ct))
        {
            return false;
        }
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(ct);
        return true;
    }
        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct){
        var category = await _context.Categories.FindAsync(new object[] { id }, ct);
        if (category == null)
        {
            return false;
        }
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
