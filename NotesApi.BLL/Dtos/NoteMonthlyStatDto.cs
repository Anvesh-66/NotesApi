namespace NotesApi.BLL.Dtos;
//for GET /notes/stats/monthly, months with 0 notes are not in the list
public class NoteMonthlyStatDto
{
    public int Year {get;set;}
    public int Month {get;set;}
    public int Count {get;set;}
}
