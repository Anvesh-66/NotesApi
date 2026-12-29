namespace NotesApi.BLL.Dtos;
//no token in here, the token would be the new admin's, not the super admin's
public class TenantResponseDto
{
    public Guid Id {get;set;}
    public string Name {get;set;}=string.Empty;
    public DateTime CreatedAt {get;set;}
    public Guid AdminUserId {get;set;}
    public string AdminEmail {get;set;}=string.Empty;
}
