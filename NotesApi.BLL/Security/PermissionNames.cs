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

    //program.cs makes one policy for each of these
    public static readonly string[] All = { NotesView, NotesCreate, NotesEditAny, NotesArchive, CategoriesManage, UsersManage };
}
