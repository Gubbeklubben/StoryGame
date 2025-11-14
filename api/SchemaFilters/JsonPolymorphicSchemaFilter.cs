using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace api.SchemaFilters;

/// <summary>
/// A Swashbuckle schema filter that automatically configures OpenAPI discriminator
/// metadata for polymorphic types marked with <see cref="JsonPolymorphicAttribute"/> 
/// and <see cref="JsonDerivedTypeAttribute"/>.
///
/// This allows Swagger UI and code generators to understand which schemas are subtypes
/// of a given base class, and how to distinguish them using a discriminator field.
/// </summary>
public class JsonPolymorphicSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        // Begin recursive schema generation for this type
        ApplyForType(context.Type, schema, context, []);
    }

    private static void ApplyForType(
        Type type,
        OpenApiSchema schema,
        SchemaFilterContext context,
        HashSet<Type> visited)
    {
        // Skip type if already seen, to avoid infinite recursion
        if (!visited.Add(type))
            return;

        // Check if type is annotated as a polymorphic base ([JsonPolymorphic])
        var polyAttr = type.GetCustomAttribute<JsonPolymorphicAttribute>();
        if (polyAttr == null)
            return; // nothing to do

        // Get all declared subtypes of type ([JsonDerivedType])
        var derivedAttrs = type.GetCustomAttributes<JsonDerivedTypeAttribute>().ToList();
        if (derivedAttrs.Count == 0)
            return; // No derived types declared; nothing to map.

        // Get the declared discriminator property name, or default to "type"
        var discriminatorName = polyAttr.TypeDiscriminatorPropertyName ?? "type";

        // Define the OpenAPI discriminator metadata for this type.
        // This tells Swagger which property identifies the subtype, and maps discriminator values to schemas.
        schema.Discriminator = new OpenApiDiscriminator
        {
            PropertyName = discriminatorName,
            Mapping = derivedAttrs.ToDictionary(
                d => d.TypeDiscriminator?.ToString() ?? d.DerivedType.Name,
                d => $"#/components/schemas/{d.DerivedType.Name}"
            )
        };

        // Declare that instances of the base type can be any one of its concrete implementations.
        // This allows codegens to correctly generate the base type as a union type of its subtypes.
        schema.OneOf = derivedAttrs.Select(d => new OpenApiSchema
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.Schema,
                Id = d.DerivedType.Name
            }
        })
        .ToList();

        // Add the discriminator property to each derived type
        foreach (var d in derivedAttrs)
        {
            var derivedType = d.DerivedType;

            // If a discriminator value is not explicitly declared, use the name of the derived type
            var discriminatorValue = d.TypeDiscriminator?.ToString() ?? derivedType.Name;

            // Generate a schema for this derived type, and retrieve it from the schema repository
            context.SchemaGenerator.GenerateSchema(derivedType, context.SchemaRepository);
            var derivedSchema = context.SchemaRepository.Schemas[derivedType.Name];

            // Define the discriminator property as a single-member enum.
            // This tells codegens that this property must always be set to the discriminator value for this subtype.
            derivedSchema.Properties[discriminatorName] = new OpenApiSchema
            {
                Type = "string",
                ReadOnly = true,
                Enum = [new OpenApiString(discriminatorValue)],
            };

            // Set the discriminator property as required
            derivedSchema.Required.Add(discriminatorName);

            // Recursively apply the same logic to nested types
            ApplyForType(derivedType, derivedSchema, context, visited);
        }
    }
}