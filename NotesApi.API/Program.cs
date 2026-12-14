using NotesApi.API.Middleware;
using NotesApi.BLL;
var builder = WebApplication.CreateBuilder(args);

//without this option asp.net itself rejects empty strings before my service validation runs
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddSwaggerGen();

//api only knows the bll, bll registers itself and the dal (db, repositories, services, settings)
builder.Services.AddBusinessLogic(builder.Configuration);

var app = builder.Build();

//timing is first so it also measures the error handling
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
