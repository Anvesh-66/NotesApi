using Microsoft.EntityFrameworkCore;
namespace NotesApi.DAL.Data;
using NotesApi.DAL.Entities;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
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
            new Permission { Id = 6, Name = "users.manage", Description = "Manage users" }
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
}
