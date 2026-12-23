using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using NotesApi.BLL.Security;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NotesApi.API.Swagger;

//swagger calls this once per endpoint, it reads the [Authorize] on it and writes "who can call this" in front of the summary
//so it can never get out of date, new endpoints get it by themselves
public class WhoCanAccessFilter : IOperationFilter
{
    //the DEFAULT roles a new company gets (PermissionNames.TenantAdmin / TenantMember), super admin is the seeded one
    //if a company changes its RolePermissions in the db this text does not know, its only the default
    private static readonly Dictionary<string, string> RolesByPermission = new()
    {
        [PermissionNames.NotesView] = "Admin, Member",
        [PermissionNames.NotesCreate] = "Admin, Member",
        [PermissionNames.NotesEditAny] = "Admin",
        [PermissionNames.NotesArchive] = "Admin",
        [PermissionNames.CategoriesManage] = "Admin",
        [PermissionNames.UsersManage] = "Admin",
        [PermissionNames.TenantsManage] = "Super Admin"
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType!;

        string who;
        string detail;
        if (method.GetCustomAttribute<AllowAnonymousAttribute>() != null
            || (method.GetCustomAttribute<AuthorizeAttribute>() == null && controller.GetCustomAttribute<AuthorizeAttribute>() == null))
        {
            who = "Anyone";
            detail = "No token needed.";
        }
        else
        {
            //policy on the action wins, else the one on the controller (TenantsController has it on the class)
            var policy = method.GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).FirstOrDefault(p => p != null)
                ?? controller.GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).FirstOrDefault(p => p != null);

            if (policy == null)
            {
                who = "Any logged in user";
                detail = "Needs a valid token, no special permission.";
            }
            else
            {
                who = RolesByPermission.TryGetValue(policy, out var roles) ? roles : policy;
                detail = "Needs permission `" + policy + "` (default roles: " + who + ").";
            }
        }

        //short tag in the summary = visible in the collapsed list, next to the url
        operation.Summary = "[" + who + "] " + operation.Summary;
        //longer line on top of the description = visible when the endpoint is opened
        operation.Description = "**Who can call this:** " + detail + (string.IsNullOrEmpty(operation.Description) ? "" : "\n\n" + operation.Description);
    }
}
