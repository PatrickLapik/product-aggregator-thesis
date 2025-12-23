using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Domain.Entities.VendorAggregate;

public class Vendor : IAggregateRoot
{
    private Vendor() {}
    
    public Vendor(VendorId id, VendorName name, Url websiteUrl)
    {
        Id = id;
        Name = name;
        WebsiteUrl = websiteUrl;
    }
    public VendorId Id { get; private set; }
    public VendorName Name { get; private set; }
    public Url WebsiteUrl { get; private set; }
}