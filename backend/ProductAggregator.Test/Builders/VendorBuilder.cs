using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Test.Builders;

public class VendorBuilder
{
    VendorId Id = VendorId.From(Guid.NewGuid());
    VendorName Name = VendorName.From("Rimi");
    Url WebsiteUrl = Url.From("https://rimi.ee");
    string LogoUrl = "https://rimi.ee/logo.png";

    public VendorBuilder WithId(Guid id)
    {
        Id = VendorId.From(id);
        return this;
    }

    public VendorBuilder WithName(string name)
    {
        Name = VendorName.From(name);
        return this;
    }

    public VendorBuilder WithWebsiteUrl(string url)
    {
        WebsiteUrl = Url.From(url);
        return this;
    }

    public VendorBuilder WithLogoUrl(string url)
    {
        LogoUrl = url;
        return this;
    }

    public Vendor Build()
    {
        return new Vendor(Id, Name, WebsiteUrl, LogoUrl);
    }
}
