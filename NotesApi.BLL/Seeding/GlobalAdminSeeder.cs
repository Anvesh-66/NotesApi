namespace NotesApi.BLL.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NotesApi.BLL.Security;
using NotesApi.BLL.Settings;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;

//runs once at startup (program.cs), before any request
//not HasData: the password hash would end up in the migration = in git
public class GlobalAdminSeeder
{
    private readonly IUserRepository _userRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly GlobalAdminSettings _settings;

    public GlobalAdminSeeder(IUserRepository userRepository, IPermissionRepository permissionRepository, IPasswordHasher<User> passwordHasher, IOptions<GlobalAdminSettings> options)
    {
        _userRepository = userRepository;
        _permissionRepository = permissionRepository;
        _passwordHasher = passwordHasher;
        _settings = options.Value;
    }

    public async Task SeedAsync(CancellationToken ct)
    {
        //already there = every start after the first one, nothing to do
        if (await _userRepository.GlobalAdminExistsAsync(ct))
        {
            return;
        }
        //stop right here like with Jwt:Key, else there is no way to create any company
        if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new InvalidOperationException("No super admin yet and GlobalAdmin:Email / GlobalAdmin:Password are missing. Set them with: dotnet user-secrets set \"GlobalAdmin:Email\" <email> --project NotesApi.API (same for GlobalAdmin:Password)");
        }
        //comes from the migration (HasData), so database update has to be run first
        var permission = await _permissionRepository.GetByNameAsync(PermissionNames.TenantsManage, ct)
            ?? throw new InvalidOperationException("Permission " + PermissionNames.TenantsManage + " is missing. Run: dotnet ef database update");

        //everything here has TenantId null = global, not inside any company
        var role = new Role { Name = "SuperAdmin", Description = "Creates companies and their admins" };
        role.RolePermissions.Add(new RolePermission { PermissionId = permission.Id });

        var user = new User { Name = _settings.Name.Trim(), Email = _settings.Email.Trim().ToLower(), CreatedAt = DateTime.UtcNow };
        user.PasswordHash = _passwordHasher.HashPassword(user, _settings.Password);
        user.UserRoles.Add(new UserRole { Role = role });

        //user + role + both link rows in one save
        await _userRepository.AddWithRolesAsync(user, new List<Role> { role }, ct);
    }
}
