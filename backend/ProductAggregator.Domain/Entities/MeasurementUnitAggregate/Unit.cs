using Vogen;

namespace ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

[ValueObject<string>]
public partial struct Unit
{
    private static Validation Validate(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? Validation.Invalid("Unit cannot be empty")
            : Validation.Ok;

    private static string NormalizeInput(string value) => value.Trim().ToLower();
}
