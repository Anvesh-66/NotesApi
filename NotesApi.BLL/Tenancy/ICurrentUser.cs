namespace NotesApi.BLL.Tenancy;

//who is calling, filled from the jwt by the api (bll does not know about http)
public interface ICurrentUser
{
    Guid? UserId {get;}//"sub" claim, null = not logged in
    Guid? TenantId {get;}//"tenant_id" claim
}
