using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
[PrimaryKey(nameof(UserId), nameof(RoleId))]//same user cant get same role twice
public class UserRole
{
    public Guid? TenantId {get;set;}
    public Guid UserId {get;set;}
    public Guid RoleId {get;set;}
    //required fks cascade by default, user deleted = his role links go too
    public User User {get;set;}=null!;//null! = ef fills it, trust me compiler
    public Role Role {get;set;}=null!;
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant? Tenant {get;set;}//only here so ef makes TenantId a real fk
}
