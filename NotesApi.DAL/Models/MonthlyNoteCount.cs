namespace NotesApi.DAL.Models;
//not a table, just the shape of one GROUP BY row (dal cant use the bll dtos)
public class MonthlyNoteCount
{
    public int Year {get;set;}
    public int Month {get;set;}
    public int Count {get;set;}
}
