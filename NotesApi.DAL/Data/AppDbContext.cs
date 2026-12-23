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
    private int? CurrentTenantId => _tenantProvider.TenantId;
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
            new Tenant { Id = 1, Name = "Acme", CreatedAt = seedDate }
        );
        //the fixed list the code checks against, same for every tenant
        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = 1, Name = "notes.view", Description = "View notes" },
            new Permission { Id = 2, Name = "notes.create", Description = "Create and edit own notes" },
            new Permission { Id = 3, Name = "notes.edit.any", Description = "Edit anyone's note" },
            new Permission { Id = 4, Name = "notes.archive", Description = "Archive notes" },
            new Permission { Id = 5, Name = "categories.manage", Description = "Manage categories" },
            new Permission { Id = 6, Name = "users.manage", Description = "Manage users" },
            //only the global SuperAdmin role has this one (given by the startup seeder)
            new Permission { Id = 7, Name = "tenants.manage", Description = "Create companies and their admins" }
        );
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, TenantId = 1, Name = "Admin", Description = "Acme admin" },
            new Role { Id = 2, TenantId = 1, Name = "Member", Description = "Acme normal user" }
        );
        //real password hashing comes in assignment 8, till then nobody logs in
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, TenantId = 1, Name = "Acme Admin", Email = "admin@acme.com", PasswordHash = "not-set-yet", CreatedAt = seedDate }
        );
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { TenantId = 1, UserId = 1, RoleId = 1 }
        );
        //same 3 categories as the in memory store, now inside tenant 1
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, TenantId = 1, Name = "Personal", CreatedAt = seedDate },
            new Category { Id = 2, TenantId = 1, Name = "Work", CreatedAt = seedDate },
            new Category { Id = 3, TenantId = 1, Name = "Study", CreatedAt = seedDate }
        );
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "urgent" },
            new Tag { Id = 2, Name = "todo" },
            new Tag { Id = 3, Name = "idea" }
        );
        //who can do what in acme, another tenant just gets different rows here, no code change
        modelBuilder.Entity<RolePermission>().HasData(
            //admin gets everything
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 1 },
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 2 },
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 3 },
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 4 },
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 5 },
            new RolePermission { TenantId = 1, RoleId = 1, PermissionId = 6 },
            //member can only view and write own notes
            new RolePermission { TenantId = 1, RoleId = 2, PermissionId = 1 },
            new RolePermission { TenantId = 1, RoleId = 2, PermissionId = 2 }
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
