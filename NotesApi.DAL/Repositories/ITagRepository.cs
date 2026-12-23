namespace NotesApi.DAL.Repositories;

public interface ITagRepository{
    //tags are shared by all companies, so no tenant filter here
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    //not async: only the instructions, odata sends them later
    IQueryable<T> Query<T>();
}
