namespace NotesApi.BLL.Dtos;
//for PUT /tenant, the admin renames his own company
public class UpdateTenantDto
{
    public string Name {get;set;}=string.Empty;
}
