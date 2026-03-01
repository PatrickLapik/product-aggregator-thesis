using Vogen;

[ValueObject<Guid>]
public readonly partial struct ShoppingCartId
{
    private static Validation Validate(Guid guid) =>
        guid == Guid.Empty
            ? Validation.Invalid("ShoppingCartId must set to non-default value")
            : Validation.Ok;
}
