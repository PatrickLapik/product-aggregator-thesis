using Vogen;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

[ValueObject<Guid>]
public partial struct ProductNutritionId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty
            ? Validation.Invalid("ProductNutritionId cannot be a default value")
            : Validation.Ok;
}
