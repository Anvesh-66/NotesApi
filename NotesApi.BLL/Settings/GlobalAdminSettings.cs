namespace NotesApi.BLL.Settings;
//from user secrets (GlobalAdmin:Email / GlobalAdmin:Password), never in appsettings or git
public class GlobalAdminSettings
{
    public string Name {get;set;}="Super Admin";
    public string Email {get;set;}=string.Empty;
    public string Password {get;set;}=string.Empty;
}
