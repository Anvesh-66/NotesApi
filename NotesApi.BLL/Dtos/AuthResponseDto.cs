namespace NotesApi.BLL.Dtos;
public class AuthResponseDto
{
    public string AccessToken {get;set;}=string.Empty;
    public DateTime ExpiresAt {get;set;}//utc
}
