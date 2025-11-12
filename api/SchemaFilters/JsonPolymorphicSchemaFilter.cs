using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace api.SchemaFilters
{
    public class JsonPolymorphicSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            var type = context.Type;
            var polyAttr = type.GetCustomAttribute<JsonPolymorphicAttribute>();
            if (polyAttr == null)
                return;

            var derivedAttrs = type.GetCustomAttributes<JsonDerivedTypeAttribute>().ToList();
            if (derivedAttrs.Count == 0)
                return;

            schema.Discriminator = new OpenApiDiscriminator
            {
                PropertyName = polyAttr.TypeDiscriminatorPropertyName ?? "type",
                Mapping = derivedAttrs.ToDictionary(
                    d => d.TypeDiscriminator?.ToString() ?? d.DerivedType.Name,
                    d => $"#/components/schemas/{d.DerivedType.Name}"
                )
            };

            schema.OneOf = derivedAttrs
                .Select(d => new OpenApiSchema
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.Schema,
                        Id = d.DerivedType.Name
                    }
                })
                .ToList();

            // Force generation of derived type schemas
            foreach (var d in derivedAttrs)
            {
                // This will ensure the schema is actually created in Components
                context.SchemaGenerator.GenerateSchema(d.DerivedType, context.SchemaRepository);
            }
        }
    }
}
