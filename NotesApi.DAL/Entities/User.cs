using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[Index(nameof(Email), IsUnique = true)]//global email, login finds the user without knowing tenant
public class User
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public Guid? TenantId {get;set;}//null = global admin, not inside any company
    [MaxLength(100)]
    public string Name {get;set;}=string.Empty;
    [MaxLength(256)]
    public string Email {get;set;}=string.Empty;
    [MaxLength(255)]
    public string PasswordHash {get;set;}=string.Empty;//never the real password
    public DateTime CreatedAt {get;set;}
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant? Tenant {get;set;}
    public List<UserRole> UserRoles {get;set;}=new();
}
