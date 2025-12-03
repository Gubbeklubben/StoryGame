using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace api.SchemaFilters;

/// <summary>
/// A Swashbuckle schema filter that marks all non-nullable properties as <c>required</c> in Swagger.
/// (By default, Swashbuckle only does this for properties with explicit [Required] annotations.)
/// </summary>
public class RequiredSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        foreach (var prop in schema.Properties)
        {
            // Add property to list of required properties if not nullable
            if (!prop.Value.Nullable)
                schema.Required.Add(prop.Key);

            // Make property non-nullable, as it being non-required is sufficient for correct TypeScript codegen
            prop.Value.Nullable = false;
        }
    }
}