namespace NotesApi.BLL.Dtos;
//no user id here, it is always the logged in user (from the jwt)
public class ChangePasswordDto
{
    public string CurrentPassword {get;set;}=string.Empty;
    public string NewPassword {get;set;}=string.Empty;
}
