using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[Index(nameof(TenantId), nameof(Name), IsUnique = true)]//sql server skips rows with null TenantId, so global roles not checked
public class Role
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public Guid? TenantId {get;set;}//null = global role
    [MaxLength(100)]
    public string Name {get;set;}=string.Empty;
    [MaxLength(255)]
    public string? Description {get;set;}
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant? Tenant {get;set;}
    public List<UserRole> UserRoles {get;set;}=new();
    public List<RolePermission> RolePermissions {get;set;}=new();
}
