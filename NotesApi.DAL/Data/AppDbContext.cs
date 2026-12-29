using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Data;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Tenancy;
public class AppDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider) : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    //read again on every query, so each request gets its own company (from its jwt)
    private Guid? CurrentTenantId => _tenantProvider.TenantId;
    //one DbSet = one table
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Note> Notes => Set<Note>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //global query filters: ef adds WHERE TenantId = @current to EVERY query on these tables by itself
        //nobody logged in (null) = TenantId = NULL = no rows at all
        modelBuilder.Entity<Note>().HasQueryFilter(n => n.TenantId == CurrentTenantId);
        modelBuilder.Entity<Category>().HasQueryFilter(c => c.TenantId == CurrentTenantId);

        //fixed date, DateTime.Now would make every new migration think the seed changed
        var seedDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Tenant>().HasData(
            new Tenant { Id = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Acme", CreatedAt = seedDate }
        );
        //the fixed list the code checks against, same for every tenant
        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = new Guid("1778914e-49ed-4856-a06a-b65bf37d469e"), Name = "notes.view", Description = "View notes" },
            new Permission { Id = new Guid("7332f0b1-dfd2-450a-b285-8b243327a58b"), Name = "notes.create", Description = "Create and edit own notes" },
            new Permission { Id = new Guid("4790e97e-fc4b-4013-993f-09c5a6120362"), Name = "notes.edit.any", Description = "Edit anyone's note" },
            new Permission { Id = new Guid("cc26b6fb-016e-4f55-826a-8f7370e6d319"), Name = "notes.archive", Description = "Archive notes" },
            new Permission { Id = new Guid("fc54a1f6-9df6-4e41-b5c2-9411dbc02cfe"), Name = "categories.manage", Description = "Manage categories" },
            new Permission { Id = new Guid("b7b30234-25ee-4211-a0c9-6c22208f286a"), Name = "users.manage", Description = "Manage users" },
            //only the global SuperAdmin role has this one (assigned by 02_SuperAdmin.sql)
            new Permission { Id = new Guid("532adc51-032e-4833-aeab-44e219501b78"), Name = "tenants.manage", Description = "Create companies and their admins" }
        );
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Admin", Description = "Acme admin" },
            new Role { Id = new Guid("9d04a21b-7c6a-47a4-a7db-bca7293e4243"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Member", Description = "Acme normal user" }
        );
        //real password hashing comes in assignment 8, till then nobody logs in
        modelBuilder.Entity<User>().HasData(
            new User { Id = new Guid("cc8d298b-87dc-4b75-8912-544e4fc8eee0"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Acme Admin", Email = "admin@acme.com", PasswordHash = "not-set-yet", CreatedAt = seedDate }
        );
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), UserId = new Guid("cc8d298b-87dc-4b75-8912-544e4fc8eee0"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d") }
        );
        //same 3 categories as the in memory store, now inside tenant 1
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = new Guid("d45c0181-aa06-4b7e-baee-c5ece05b6fd5"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Personal", CreatedAt = seedDate },
            new Category { Id = new Guid("d598112a-a715-4a97-9178-809adb4a5139"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Work", CreatedAt = seedDate },
            new Category { Id = new Guid("f6cdf4b6-3638-4169-a353-65a33ab4e312"), TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), Name = "Study", CreatedAt = seedDate }
        );
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = new Guid("f6e768b2-62eb-48c2-8423-03e8f901296c"), Name = "urgent" },
            new Tag { Id = new Guid("92c68a43-9964-4cb0-8b83-a601fb7ac822"), Name = "todo" },
            new Tag { Id = new Guid("1e8b8cc4-cb78-48e4-aa1a-c027b053f410"), Name = "idea" }
        );
        //who can do what in acme, another tenant just gets different rows here, no code change
        modelBuilder.Entity<RolePermission>().HasData(
            //admin gets everything
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("1778914e-49ed-4856-a06a-b65bf37d469e") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("7332f0b1-dfd2-450a-b285-8b243327a58b") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("4790e97e-fc4b-4013-993f-09c5a6120362") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("cc26b6fb-016e-4f55-826a-8f7370e6d319") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("fc54a1f6-9df6-4e41-b5c2-9411dbc02cfe") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("16a01558-2942-40ee-bb31-706f1c049d0d"), PermissionId = new Guid("b7b30234-25ee-4211-a0c9-6c22208f286a") },
            //member can only view and write own notes
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("9d04a21b-7c6a-47a4-a7db-bca7293e4243"), PermissionId = new Guid("1778914e-49ed-4856-a06a-b65bf37d469e") },
            new RolePermission { TenantId = new Guid("a28b4924-1c77-4161-91f8-97c6af07ad97"), RoleId = new Guid("9d04a21b-7c6a-47a4-a7db-bca7293e4243"), PermissionId = new Guid("7332f0b1-dfd2-450a-b285-8b243327a58b") }
        );
    }

    //every save goes through here (repositories call SaveChangesAsync), so TenantId can never be forgotten or faked
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        StampTenant();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        StampTenant();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void StampTenant()
    {
        foreach (var entry in ChangeTracker.Entries<ITenantOwned>())
        {
            if (entry.State == EntityState.Added)
            {
                //new row: whatever TenantId was set before is overwritten with the one from the jwt
                entry.Entity.TenantId = CurrentTenantId
                    ?? throw new InvalidOperationException("Cannot save " + entry.Entity.GetType().Name + " without a logged in tenant.");
            }
            else if (entry.State == EntityState.Modified)
            {
                //existing row: TenantId is left out of the UPDATE, a row can never move to another company
                entry.Property(nameof(ITenantOwned.TenantId)).IsModified = false;
            }
        }
    }
}
