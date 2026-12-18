using NotesApi.API.Middleware;
using NotesApi.API.ExceptionHandlers;
using NotesApi.BLL;
using Microsoft.AspNetCore.OData;
var builder = WebApplication.CreateBuilder(args);

//without this option asp.net itself rejects empty strings before fluentvalidation runs
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
//odata is off by default, this says which $ words clients can use, $top can be max 50
.AddOData(options => options.Select().Filter().OrderBy().Count().SetMaxTop(50));

builder.Services.AddSwaggerGen();

//one error shape for the whole api (ProblemDetails) and my handler that picks the status code
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//api only knows the bll, bll registers itself and the dal (db, repositories, services, settings)
builder.Services.AddBusinessLogic(builder.Configuration);

var app = builder.Build();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
