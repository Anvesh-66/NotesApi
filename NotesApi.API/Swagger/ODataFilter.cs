using Microsoft.AspNetCore.OData.Query;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NotesApi.API.Swagger;

public sealed class ODataFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!context.MethodInfo.IsDefined(typeof(EnableQueryAttribute), true)) return;

        var example = context.ApiDescription.RelativePath?.Split('/').Last() switch
        {
            "notes" => "contains(Title,'Plan')",
            "users" => "Role eq 'Admin'",
            _ => "contains(Name,'a')"
        };
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "$filter",
            In = ParameterLocation.Query,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String },
            Description = $"OData expression only, for example `{example}`"
        });
    }
}
