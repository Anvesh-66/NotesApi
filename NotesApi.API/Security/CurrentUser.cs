using NotesApi.BLL.Tenancy;

namespace NotesApi.API.Security;

//reads the claims that the jwt middleware already checked and put in HttpContext.User
//only ids from the token are trusted, never ids from the body, url or a header
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId => ReadClaim("sub");
    public Guid? TenantId => ReadClaim("tenant_id");

    private Guid? ReadClaim(string type)
    {
        //no request (startup, ef tools) or no token = no claim = null
        var value = _httpContextAccessor.HttpContext?.User.FindFirst(type)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
