using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotesApi.BLL.Seeding;
using NotesApi.BLL.Services;
using NotesApi.BLL.Settings;
using NotesApi.BLL.Tenancy;
using NotesApi.DAL;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Tenancy;

namespace NotesApi.BLL;

//bll registers its own stuff and asks the dal to register itself
//so the api only calls this one method and never sees the dal
public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, IConfiguration configuration)
    {
        //connection string still lives in the api's appsettings, we just pass it down
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing in appsettings.");
        services.AddDataAccess(connectionString);

        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IRoleService, RoleService>();
        //runs once at startup from program.cs, scoped because it uses the db
        services.AddScoped<GlobalAdminSeeder>();
        //Email/Password from user secrets
        services.Configure<GlobalAdminSettings>(configuration.GetSection("GlobalAdmin"));
        //dbcontext asks for ITenantProvider, it gets the tenant of the current request (ICurrentUser comes from the api)
        services.AddScoped<ITenantProvider, CurrentUserTenantProvider>();
        //PasswordHasher has no state, one for the whole app is enough
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        //MaxNotes comes from appsettings
        services.Configure<NoteSettings>(configuration.GetSection("NoteSettings"));
        //Issuer/Audience/ExpiryMinutes from appsettings, Key from user secrets, both end up in the same config
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        //finds every IRegister class in the bll (MappingConfig) and loads its rules once at startup
        TypeAdapterConfig.GlobalSettings.Scan(typeof(DependencyInjection).Assembly);

        //finds every AbstractValidator in the bll and registers it as IValidator<TheDto>
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
