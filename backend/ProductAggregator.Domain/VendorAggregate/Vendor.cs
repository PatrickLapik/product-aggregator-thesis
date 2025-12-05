using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.VendorAggregate;

public class Vendor : IAggregateRoot
{
    private Vendor() {}
    
    public Vendor(VendorId id, VendorName name, Url url)
    {
        Id = id;
        Name = name;
        WebsiteUrl = url;
    }
    public VendorId Id { get; private set; }
    public VendorName Name { get; private set; }
    public Url WebsiteUrl { get; private set; }
} 