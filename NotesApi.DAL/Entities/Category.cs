using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[Index(nameof(TenantId), nameof(Name), IsUnique = true)]//two tenants can both have "Meetings"
public class Category : ITenantOwned
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public Guid TenantId {get;set;}//not nullable, a category always belongs to a company
    [MaxLength(100)]
    public string Name {get;set;}=string.Empty;
    public DateTime CreatedAt {get;set;}
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant Tenant {get;set;}=null!;
    public List<Note> Notes {get;set;}=new();//used later for "cant delete if it has notes"
}
