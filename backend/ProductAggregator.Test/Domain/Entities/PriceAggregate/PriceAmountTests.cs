using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Test.Domain.Entities.PriceAggregate;

public class PriceBaseAmountShould
{
    [Fact]
    public void ThrowWhenAmountIsNegative()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceBaseAmount.From(-69.0m));
    }

    [Fact]
    public void ThrowWhenAmountHasMoreThan2DecimalPlaces()
    {
        Assert.Throws<ValueObjectValidationException>(() => PriceBaseAmount.From(12.124m));
    }

    [Fact]
    public void CreateWhenValidPrice()
    {
        var price = PriceBaseAmount.From(10.00m);

        Assert.Equal(10.00m, price.Value);
    }
}
