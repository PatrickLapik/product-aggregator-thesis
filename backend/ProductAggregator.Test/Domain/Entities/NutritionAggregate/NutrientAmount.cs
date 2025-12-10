using Vogen;

namespace ProductAggregator.Test.Domain.Entities.NutritionAggregate;

public class NutrientAmountShould
{
    [Fact]    
    public void ThrowWhenAmountIsNegative()
    {
        Assert.Throws<ValueObjectValidationException>(() => NutrientAmount.From(-1));
    }
    
    [Fact]
    public void CreateWhenAmountIsPositive()
    {
        var amount = 1;
        var nutrientAmount = NutrientAmount.From(amount);
        
        Assert.Equal(amount, nutrientAmount.Value);
    }
    
    [Fact]
    public void CreateWhenAmountIsZero()
    {
        var amount = 0;
        var nutrientAmount = NutrientAmount.From(amount);
        
        Assert.Equal(amount, nutrientAmount.Value);
    }
    
    [Fact]
    public void ThrowWhenNotANumber()
    {
        Assert.Throws<ValueObjectValidationException>(() => NutrientAmount.From(double.NaN));
    }
}