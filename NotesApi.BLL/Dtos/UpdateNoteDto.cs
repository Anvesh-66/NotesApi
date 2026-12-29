namespace NotesApi.BLL.Dtos;

//for PUT /notes/{id}
public class UpdateNoteDto
{
    public string Title {get;set;}=string.Empty;
    public string Content {get;set;}=string.Empty;
    public Guid CategoryId {get;set;}
    public Guid? TagId {get;set;}//null = remove the tag (PUT replaces the whole note)
    //no IsArchived here, archiving only goes through /archive and /unarchive so notes.archive is always checked
    //the version the client was looking at (from GET), if someone saved since then the update is refused with 409
    public byte[] RowVersion {get;set;}=Array.Empty<byte>();
}
