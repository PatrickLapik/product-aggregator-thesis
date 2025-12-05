using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.VendorAggregate;

public class Vendor : IAggregateRoot
{
    private Vendor() {}
    public VendorId Id { get; init; }
    public VendorName Name { get; init; }
} 