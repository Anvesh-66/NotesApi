namespace NotesApi.DAL.Repositories;
using NotesApi.DAL.Entities;

public interface IPermissionRepository{
    Task<List<Permission>> GetAllAsync(CancellationToken ct);
}
