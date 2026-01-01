using ProductAggregator.Domain.Exceptions;

namespace ProductAggregator.Test.Domain.Entities.PriceAggregate;

public class PriceShould
{
    [Fact]
    public void CreateWhenValidPrice()
    {
        var guid = Guid.NewGuid();

        var price = new PriceBuilder()
            .WithId(guid)
            .Build(); 
        
        Assert.Equal(guid, price.Id.Value);
    }
    
    [Fact]
    public void ThrowWhenValidToIsOlderThanValidFrom()
    {
        var validFrom = DateTime.UtcNow;
        var validTo = DateTime.UtcNow.AddDays(-1);
        
        var price = new PriceBuilder()
            .WithValidFrom(validFrom)
            .WithValidTo(validTo);
        
        Assert.Throws<DomainException>(price.Build);
    }
    
    [Fact]
    public void ExpirePriceWithExpireMethod()
    {
        var price = new PriceBuilder()
            .Build();
        
        Assert.Null(price.ValidTo);
        
        price.Expire();
        
        Assert.NotNull(price.ValidTo);
    }
}