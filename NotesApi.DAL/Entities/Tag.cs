using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[Index(nameof(Name), IsUnique = true)]
public class Tag
{
    public Guid Id {get;set;} = Guid.NewGuid();
    [MaxLength(50)]
    public string Name {get;set;}=string.Empty;//shared by all tenants, so no TenantId
}
