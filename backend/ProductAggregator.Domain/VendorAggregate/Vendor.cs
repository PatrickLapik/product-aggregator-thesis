using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.VendorAggregate;

public class Vendor : IAggregateRoot
{
    VendorId Id { get; init; }
} 