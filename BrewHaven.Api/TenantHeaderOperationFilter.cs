using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BrewHaven.Api;

/// <summary>Adds the X-Tenant header box to every Swagger operation except GET /api/tenants.</summary>
public sealed class TenantHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.RelativePath?.StartsWith("api/tenants", StringComparison.OrdinalIgnoreCase) == true) return;
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = TenantMiddleware.HeaderName,
            In = ParameterLocation.Header,
            Required = true,
            Description = "Shop code from GET /api/tenants, e.g. TENANTA",
            Schema = new OpenApiSchema { Type = "string" },
        });
    }
}
