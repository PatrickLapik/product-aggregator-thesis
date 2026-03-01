using Vogen;

namespace ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

[ValueObject<decimal>]
public readonly partial struct Quantity
{
    private static Validation Validate(decimal value) =>
        value <= 0 ? Validation.Invalid("Quantity must be greater than zero") : Validation.Ok;
}
