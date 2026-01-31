using Vogen;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

[ValueObject<decimal>]
public partial struct PriceMultiplier
{
    private static Validation Validate(decimal value)
    {
        var maxDecimalPlaces = 5;

        if (value < 0m)
            return Validation.Invalid("PriceMultiplier cannot be negative");

        if (value > 1m)
            return Validation.Invalid("PriceMulitplier cannot be higher than 1");

        if (decimal.Round(value, maxDecimalPlaces) != value)
            return Validation.Invalid(
                $"PriceMultiplier cannot have more than {maxDecimalPlaces} decimal places"
            );

        return Validation.Ok;
    }
}
