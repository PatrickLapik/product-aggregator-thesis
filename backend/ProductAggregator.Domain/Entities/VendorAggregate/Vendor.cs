using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.Entities.VendorAggregate;

public class Vendor : AggregateRoot
{
    private Vendor() { }

    public Vendor(VendorId id, VendorName name, Url websiteUrl, string logoUrl)
    {
        Id = id;
        Name = name;
        WebsiteUrl = websiteUrl;
        LogoUrl = logoUrl;
    }

    public VendorId Id { get; private set; }
    public VendorName Name { get; private set; }
    public Url WebsiteUrl { get; private set; }
    public string LogoUrl { get; private set; } = null!;
}
