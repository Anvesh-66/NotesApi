namespace NotesApi.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL.Data;
using NotesApi.DAL.Entities;

public class PermissionRepository : IPermissionRepository{
    private readonly AppDbContext _context;
    public PermissionRepository(AppDbContext context)
    {
        _context = context;
    }

    //the fixed list (notes.view, notes.create ...), same for every tenant
    public async Task<List<Permission>> GetAllAsync(CancellationToken ct){
        return await _context.Permissions.ToListAsync(ct);
    }
}
