using ProductAggregator.Domain.Common;
using Vogen;

namespace ProductAggregator.Test.Domain.Entities.VendorAggregate;

public class WebsiteUrlShould
{
    [Fact]
    public void ThrowWhenEmptyString()
    {
        Assert.Throws<ValueObjectValidationException>(() => Url.From("  "));
    }

    [Fact]
    public void ThrowWhenNotAbsolute()
    {
        Assert.Throws<ValueObjectValidationException>(() => Url.From("\\hello\\world"));
    }

    [Fact]
    public void ThrowWhenNotHttpsOrHttp()
    {
        Assert.Throws<ValueObjectValidationException>(() => Url.From("ftp://hello.com"));
    }
    
    [Fact]
    public void RemoveLeadingSlashOnCreation()
    {
        var url = Url.From("https://hello.world/api/");
        
        Assert.Equal("https://hello.world/api", url.Value);
    }
}