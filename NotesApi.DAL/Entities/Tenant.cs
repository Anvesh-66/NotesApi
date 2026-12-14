using System.ComponentModel.DataAnnotations;
namespace NotesApi.DAL.Entities;
public class Tenant
{
    public int Id {get;set;}
    [MaxLength(150)]
    public string Name {get;set;}=string.Empty;
    public DateTime CreatedAt {get;set;}
    //one tenant has many of these
    public List<User> Users {get;set;}=new();
    public List<Category> Categories {get;set;}=new();
}
