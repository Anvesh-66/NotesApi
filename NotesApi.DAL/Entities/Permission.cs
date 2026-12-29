using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[Index(nameof(Name), IsUnique = true)]
public class Permission
{
    public Guid Id {get;set;} = Guid.NewGuid();
    [MaxLength(100)]
    public string Name {get;set;}=string.Empty;//like "notes.view", code checks these names
    [MaxLength(255)]
    public string? Description {get;set;}
}
