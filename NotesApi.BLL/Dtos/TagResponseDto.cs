namespace NotesApi.BLL.Dtos;
//client uses Id as tagId when it creates or updates a note
public class TagResponseDto
{
    public int Id {get;set;}
    public string Name {get;set;}=string.Empty;
}
