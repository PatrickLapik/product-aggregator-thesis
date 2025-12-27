using Vogen;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

[ValueObject<decimal>]
public partial struct PriceAmount
{
    private static Validation Validate(decimal value)
    {
        if (value < 0)
            return Validation.Invalid("PriceAmount cannot be negative");
        
        if (decimal.Round(value, 2) != value)
            return Validation.Invalid("PriceAmount cannot have more than 2 decimal places");
        
        return Validation.Ok;
    }
}