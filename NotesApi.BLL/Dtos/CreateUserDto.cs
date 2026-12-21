namespace NotesApi.BLL.Dtos;
//no TenantId: the new user always joins the admin's own company (from the jwt)
public class CreateUserDto
{
    public string Name {get;set;}=string.Empty;
    public string Email {get;set;}=string.Empty;
    public string Password {get;set;}=string.Empty;
    public string Role {get;set;}="Member";//role NAME inside my company, not an id
}
