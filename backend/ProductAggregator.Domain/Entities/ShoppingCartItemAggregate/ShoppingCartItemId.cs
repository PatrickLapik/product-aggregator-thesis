using Vogen;

namespace ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

[ValueObject<Guid>]
public readonly partial struct ShoppingCartItemId
{
    private static Validation Validate(Guid guid) =>
        guid == Guid.Empty
            ? Validation.Invalid("ShoppingCartItemId must set to non-default value")
            : Validation.Ok;
}
