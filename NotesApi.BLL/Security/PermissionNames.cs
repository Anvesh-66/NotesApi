namespace NotesApi.BLL.Security;

//same names as the Permissions table, endpoints say WHICH permission they need
//WHO has it (role -> permission) is only in the db, per tenant, never in code
public static class PermissionNames
{
    public const string NotesView = "notes.view";
    public const string NotesCreate = "notes.create";
    public const string NotesEditAny = "notes.edit.any";
    public const string NotesArchive = "notes.archive";
    public const string CategoriesManage = "categories.manage";
    public const string UsersManage = "users.manage";
    //global only, super admin creates companies with it. NEVER give this to a tenant role
    public const string TenantsManage = "tenants.manage";

    //program.cs makes one policy for each of these
    public static readonly string[] All = { NotesView, NotesCreate, NotesEditAny, NotesArchive, CategoriesManage, UsersManage, TenantsManage };

    //what a new company's roles get, written out by hand on purpose
    //(not "all permissions", else tenants.manage would end up with every company admin)
    public static readonly string[] TenantAdmin = { NotesView, NotesCreate, NotesEditAny, NotesArchive, CategoriesManage, UsersManage };
    public static readonly string[] TenantMember = { NotesView, NotesCreate };
}
