namespace NotesApi.BLL.Dtos;
//no TenantId here on purpose, register always makes a new company
public class RegisterDto
{
    public string CompanyName {get;set;}=string.Empty;
    public string Name {get;set;}=string.Empty;
    public string Email {get;set;}=string.Empty;
    public string Password {get;set;}=string.Empty;
}
