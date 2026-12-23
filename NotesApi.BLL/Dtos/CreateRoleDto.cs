namespace NotesApi.BLL.Dtos;
//new role starts with no permissions, they are added one by one with POST /roles/{id}/permissions/{permissionId}
public class CreateRoleDto
{
    public string Name {get;set;}=string.Empty;
    public string? Description {get;set;}
}
