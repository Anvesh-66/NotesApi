namespace NotesApi.BLL.Dtos;
//super admin sends this, the company and its first admin are made together
public class CreateTenantDto
{
    public string CompanyName {get;set;}=string.Empty;
    public string AdminName {get;set;}=string.Empty;
    public string AdminEmail {get;set;}=string.Empty;
    public string AdminPassword {get;set;}=string.Empty;//first password, the admin can change it later
}
