using Vogen;

namespace ProductAggregator.Domain.VendorAggregate;

[ValueObject<Guid>(conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct VendorId
{
    private static Validation Validate(Guid value) => value != Guid.Empty ? Validation.Ok : Validation.Invalid("VendorId must set to non-default value");
}