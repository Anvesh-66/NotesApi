namespace NotesApi.BLL.Dtos;
public class PermissionResponseDto
{
    public Guid Id {get;set;}
    public string Name {get;set;}=string.Empty;
    public string? Description {get;set;}
}
