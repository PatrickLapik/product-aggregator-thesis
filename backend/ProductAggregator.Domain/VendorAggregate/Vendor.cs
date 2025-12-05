using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.VendorAggregate;

public class Vendor : IAggregateRoot
{
    private Vendor() {}
    
    public Vendor(VendorId id, VendorName name)
    {
        Id = id;
        Name = name;
    }
    public VendorId Id { get; private set; }
    public VendorName Name { get; private set; }
    
} 