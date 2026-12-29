using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Entities;
//not unique, just makes "notes of this category / this user inside my tenant" fast
[Index(nameof(TenantId), nameof(CategoryId))]
[Index(nameof(TenantId), nameof(CreatedByUserId))]
public class Note : ITenantOwned
{
    public Guid Id{ get;set;} = Guid.NewGuid();
    public Guid TenantId {get;set;}
    public Guid CategoryId {get;set;}
    public Guid CreatedByUserId {get;set;}
    public Guid? TagId {get;set;}//null = no tag, a note has max one tag

    [MaxLength(200)]
    public string Title {get;set;}=string.Empty;//it gives "" insead of null so that it removes the warnings.
    public string Content {get;set;} =string.Empty;//no max length = nvarchar(max)
    public DateTime CreatedAt {get;set;}
    public DateTime UpdatedAt {get;set;}//same as CreatedAt when note is first made
    public bool IsArchived {get;set;}

    [Timestamp]
    public byte[] RowVersion {get;set;}=Array.Empty<byte>();//sql server changes it on every save, used to catch two people editing at once

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Tenant Tenant {get;set;}=null!;
    [DeleteBehavior(DeleteBehavior.Restrict)]//cant delete a category that still has notes
    public Category Category {get;set;}=null!;
    [ForeignKey(nameof(CreatedByUserId))]//name doesnt match "UserId" so tell ef which number goes with this
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User CreatedByUser {get;set;}=null!;
    [DeleteBehavior(DeleteBehavior.SetNull)]//tag deleted = note stays, just loses its tag
    public Tag? Tag {get;set;}
}
