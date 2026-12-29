 using NotesApi.DAL.Tenancy;

namespace NotesApi.BLL.Tenancy;

//the api cannot see dal types, so it cannot give the dbcontext its tenant directly
//bll can see both, so this just passes the tenant from ICurrentUser (api) to ITenantProvider (dal)
public class CurrentUserTenantProvider : ITenantProvider
{
    private readonly ICurrentUser _currentUser;

    public CurrentUserTenantProvider(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public Guid? TenantId => _currentUser.TenantId;
}
