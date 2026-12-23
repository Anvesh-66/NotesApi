using NotesApi.API.Middleware;
using NotesApi.API.ExceptionHandlers;
using NotesApi.BLL;
using NotesApi.BLL.Seeding;
using NotesApi.API.Swagger;
using Microsoft.AspNetCore.OData;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NotesApi.BLL.Settings;
using NotesApi.BLL.Tenancy;
using NotesApi.API.Security;
using NotesApi.BLL.Security;
using Microsoft.AspNetCore.Authorization;
var builder = WebApplication.CreateBuilder(args);

//without this option asp.net itself rejects empty strings before fluentvalidation runs
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
//odata is off by default, this says which $ words clients can use, $top can be max 50
.AddOData(options => options.Select().Filter().OrderBy().Count().SetMaxTop(50));

//adds the Authorize button, swagger then sends "Authorization: Bearer <token>" on every call
builder.Services.AddSwaggerGen(options =>
{
    //the /// summaries from the controllers, the xml file is made at build (GenerateDocumentationFile in csproj)
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, typeof(Program).Assembly.GetName().Name + ".xml"));
    //puts [Admin, Member] / [Super Admin] / [Anyone] in front of every endpoint, read from its [Authorize]
    options.OperationFilter<WhoCanAccessFilter>();
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste only the accessToken from /auth/login"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

//Issuer/Audience from appsettings, Key from user secrets
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("Jwt section is missing in appsettings.");
//HS256 needs at least 32 bytes, stop right here instead of running with no key
if (string.IsNullOrWhiteSpace(jwtSettings.Key) || Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
{
    throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 bytes. Set it with: dotnet user-secrets set \"Jwt:Key\" <value> --project NotesApi.API");
}

//every request: read "Authorization: Bearer ...", check the token, fill User with its claims
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    //keep claim names as they are in the token ("sub" stays "sub", not a long microsoft url)
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        //1. made by us
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        //2. made for us
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        //3. not expired, default allows 5 extra minutes, 30 sec is enough for clock differences
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        //4. signature matches = signed with our key and nothing was changed
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
    };
});

//one error shape for the whole api (ProblemDetails) and my handler that picks the status code
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//one policy per permission name, e.g. policy "notes.create" = "needs a token AND the notes.create permission"
//which role HAS which permission is not here, PermissionHandler reads it from the db for the caller's tenant
builder.Services.AddAuthorization(options =>
{
    foreach (var permission in PermissionNames.All)
    {
        options.AddPolicy(permission, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.Requirements.Add(new PermissionRequirement(permission));
        });
    }
});
//scoped because it uses the db (through IPermissionService), one per request
builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

//lets CurrentUser reach the HttpContext (and its User) of the request that is running now
builder.Services.AddHttpContextAccessor();
//one per request, bll and dbcontext ask for ICurrentUser and get the caller from the jwt
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

//api only knows the bll, bll registers itself and the dal (db, repositories, services, settings)
builder.Services.AddBusinessLogic(builder.Configuration);

var app = builder.Build();

//make the super admin if there is none yet. no http request here, so we open our own scope for the scoped db stuff
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<GlobalAdminSeeder>().SeedAsync(CancellationToken.None);
}

//timing is first so it also measures the error handling
app.UseMiddleware<RequestLoggingMiddleware>();
//try/catch around everything below, sends the exception to GlobalExceptionHandler
app.UseExceptionHandler();
//empty errors (like 404 for a url that does not exist) also get a ProblemDetails body
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//who are you (reads the token), has to come before
app.UseAuthentication();
//are you allowed ([Authorize] checks)
app.UseAuthorization();

app.MapControllers();

app.Run();
