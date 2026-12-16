namespace NotesApi.BLL.Dtos;

//for PUT /notes/{id}
public class UpdateNoteDto
{
    public string Title {get;set;}=string.Empty;
    public string Content {get;set;}=string.Empty;
    public int CategoryId {get;set;}
    public bool IsArchived {get;set;}
    //the version the client was looking at (from GET), if someone saved since then the update is refused with 409
    public byte[] RowVersion {get;set;}=Array.Empty<byte>();
}
