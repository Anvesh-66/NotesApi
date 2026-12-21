using Microsoft.AspNetCore.Authorization;
using NotesApi.BLL.Services;

namespace NotesApi.API.Security;

//asp.net calls this for every [Authorize(Policy = "...")], it decides yes or no by asking the db
public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;

    public PermissionHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        //request's own token so the db call stops if the client goes away
        var ct = context.Resource is HttpContext httpContext ? httpContext.RequestAborted : CancellationToken.None;
        if (await _permissionService.HasPermissionAsync(requirement.Permission, ct))
        {
            context.Succeed(requirement);
        }
        //not calling Succeed = denied: no token -> 401, token but no permission -> 403 (asp.net picks)
    }
}
