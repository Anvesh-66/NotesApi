namespace NotesApi.BLL.Dtos;

//for GET /categories/summary
public class CategorySummaryDto
{
    public Guid Id {get;set;}
    public string Name {get;set;}=string.Empty;
    public int NoteCount {get;set;}
}
