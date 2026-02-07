using ProductAggregator.Application.Features.Vendors.Commands.Create;

namespace ProductAggregator.Test.Builders;

public class VendorCommandBuilder
{
    string Name = "Rimi";
    string WebsiteUrl = "https://rimi.ee";
    string LogoUrl = "https://rimi.ee/logo.png";

    public VendorCommandBuilder WithName(string name)
    {
        Name = name;
        return this;
    }

    public VendorCommandBuilder WithWebsiteUrl(string url)
    {
        WebsiteUrl = url;
        return this;
    }

    public VendorCommandBuilder WithLogoUrl(string url)
    {
        LogoUrl = url;
        return this;
    }

    public CreateVendorCommand Build()
    {
        return new CreateVendorCommand(Name, WebsiteUrl, LogoUrl);
    }
}
