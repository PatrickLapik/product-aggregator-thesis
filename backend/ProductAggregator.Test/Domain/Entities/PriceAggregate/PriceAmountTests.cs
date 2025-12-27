using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Test.Domain.Entities.PriceAggregate;

public class PriceAmountShould
{
    [Fact]
    public void ThrowWhenAmountIsNegative()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceAmount.From(-69.0m));
    }
    
    [Fact]
    public void ThrowWhenAmountHasMoreThan2DecimalPlaces()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceAmount.From(12.124m));
    }
    
    [Fact]
    public void CreateWhenValidPrice()
    {
        var price = PriceAmount.From(10.00m);
        
        Assert.Equal(10.00m, price.Value);
    }
}