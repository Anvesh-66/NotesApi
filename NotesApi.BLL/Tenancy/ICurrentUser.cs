namespace NotesApi.BLL.Tenancy;

//who is calling, filled from the jwt by the api (bll does not know about http)
public interface ICurrentUser
{
    int? UserId {get;}//"sub" claim, null = not logged in
    int? TenantId {get;}//"tenant_id" claim
}
