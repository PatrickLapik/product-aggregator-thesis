using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Test.Domain.Entities.PriceAggregate;

public class PriceMultiplierShould
{
    [Fact]
    public void ThrowWhenMultiplierIsNegative()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceMultiplier.From(-69.0m));
    }
    
    [Fact]
    public void ThrowWhenMultiplierHasMoreThan5DecimalPlaces()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceMultiplier.From(0.999999m));
    }
    
    [Fact]
    public void ThrowWhenMultiplierIsHigherThan1()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceMultiplier.From(1.01m));
    }
    
    [Fact]
    public void CreateWhenValidMultiplier()
    {
        var price = PriceMultiplier.From(0.952m);
        
        Assert.Equal(0.952m, price.Value);
    }
}