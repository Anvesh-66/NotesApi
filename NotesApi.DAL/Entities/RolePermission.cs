using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[PrimaryKey(nameof(RoleId), nameof(PermissionId))]
public class RolePermission
{
    public Guid? TenantId {get;set;}
    public Guid RoleId {get;set;}
    public Guid PermissionId {get;set;}
    public Role Role {get;set;}=null!;
    public Permission Permission {get;set;}=null!;
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant? Tenant {get;set;}//only here so ef makes TenantId a real fk
}
