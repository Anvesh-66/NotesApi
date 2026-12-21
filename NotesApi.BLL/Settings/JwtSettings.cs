namespace NotesApi.BLL.Settings;

//filled from the "Jwt" section, Key comes from user secrets not appsettings
public class JwtSettings
{
    public string Issuer {get;set;}=string.Empty;
    public string Audience {get;set;}=string.Empty;
    public int ExpiryMinutes {get;set;}
    public string Key {get;set;}=string.Empty;
}
