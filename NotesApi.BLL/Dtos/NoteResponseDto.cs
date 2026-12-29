namespace NotesApi.BLL.Dtos;

//this is what goes back to the client, not the Note entity
public class NoteResponseDto
{
    public Guid Id {get;set;}
    public string Title {get;set;}=string.Empty;
    public string Content {get;set;}=string.Empty;
    public Guid CategoryId {get;set;}//client needs the ids to send them back on PUT
    public string CategoryName {get;set;}=string.Empty;
    public Guid? TagId {get;set;}
    public string? TagName {get;set;}//null when the note has no tag
    public bool IsArchived {get;set;}
    public DateTime CreatedAt {get;set;}
    public DateTime? UpdatedAt {get;set;}
    //version of the note, changes on every save. client must send it back on PUT (shows as base64 text in json)
    public byte[] RowVersion {get;set;}=Array.Empty<byte>();
}
