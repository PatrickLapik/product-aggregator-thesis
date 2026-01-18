using Vogen;

namespace ProductAggregator.Domain.Entities.VendorAggregate;

[ValueObject<Guid>]
public readonly partial struct VendorId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty
            ? Validation.Ok
            : Validation.Invalid("VendorId must set to non-default value");
}
