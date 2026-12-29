namespace NotesApi.BLL.Dtos;
public class RoleResponseDto
{
    public Guid Id {get;set;}
    public string Name {get;set;}=string.Empty;
    public string? Description {get;set;}
    public List<string> Permissions {get;set;}=new();//names, like "notes.view"
}
