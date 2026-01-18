using Vogen;

namespace ProductAggregator.Domain.Entities.CategoryAggregate;

[ValueObject<string>]
public readonly partial struct CategoryName
{
    private static Validation Validate(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? Validation.Invalid("Category name cannot be empty")
            : Validation.Ok;

    private static string NormalizeInput(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return value;

        var capitalized = value
            .Split(" ")
            .Select(word => char.ToUpper(word[0]) + word[1..].ToLower());

        return string.Join(" ", capitalized);
    }
}
