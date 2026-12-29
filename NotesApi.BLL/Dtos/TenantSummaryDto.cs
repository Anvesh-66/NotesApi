namespace NotesApi.BLL.Dtos;
//one row in the super admin's company list
public class TenantSummaryDto
{
    public Guid Id {get;set;}
    public string Name {get;set;}=string.Empty;
    public DateTime CreatedAt {get;set;}
    public int UserCount {get;set;}
}
