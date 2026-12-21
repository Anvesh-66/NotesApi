namespace NotesApi.BLL.Services;

public interface IPermissionService{
    //checks the logged in user (from the jwt), not a user id from the client
    Task<bool> HasPermissionAsync(string permissionName, CancellationToken ct);
}
