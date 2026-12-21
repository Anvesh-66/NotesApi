namespace NotesApi.DAL.Entities;

//marks the tables that belong to one company, dbcontext filters and stamps TenantId on these
public interface ITenantOwned
{
    int TenantId {get;set;}
}
