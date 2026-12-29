namespace NotesApi.DAL.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
public class TagRepository : ITagRepository{
    private readonly AppDbContext _context;

    public TagRepository(AppDbContext context){
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct){
        return await _context.Tags.AnyAsync(t => t.Id == id, ct);
    }

    public IQueryable<T> Query<T>(){
        return _context.Tags
            .OrderBy(t => t.Name)
            .ProjectToType<T>();
    }
}
