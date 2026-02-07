using System.ComponentModel;
using NJsonSchema.Generation;

namespace ProductAggregator.Api.Swagger;

public class DisplayNameSchemaNameGenerator : ISchemaNameGenerator
{
    public string Generate(Type type)
    {
        var displayName = type.GetCustomAttributes(typeof(DisplayNameAttribute), false)
            .OfType<DisplayNameAttribute>()
            .FirstOrDefault();

        return displayName?.DisplayName ?? type.Name;
    }
}
