namespace NotesApi.DAL.Tenancy;

//dal only asks "which company is this request for", it does not care where the answer comes from (jwt)
public interface ITenantProvider
{
    Guid? TenantId {get;}//null = nobody logged in
}
