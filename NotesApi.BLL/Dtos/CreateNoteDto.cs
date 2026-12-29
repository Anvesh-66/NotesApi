namespace NotesApi.BLL.Dtos;

//what the client sends in POST /notes
public class CreateNoteDto
{
    public string Title {get;set;}=string.Empty;
    public string Content {get;set;}=string.Empty;
    public Guid CategoryId {get;set;}
    public Guid? TagId {get;set;}//optional, null = no tag
}
