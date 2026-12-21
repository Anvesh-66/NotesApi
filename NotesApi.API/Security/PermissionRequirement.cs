using Microsoft.AspNetCore.Authorization;

namespace NotesApi.API.Security;

//"this endpoint needs permission X", one per policy, X is a name like "notes.create"
public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission {get;}

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}
