using Vogen;

namespace ProductAggregator.Test.Domain.Entities.VolumeAggregate;

public class VolumeAmountShould
{
    [Fact]    
    public void ThrowWhenAmountIsNegative()
    {
        Assert.Throws<ValueObjectValidationException>(() => VolumeAmount.From(-1));
    }
    
    [Fact]
    public void CreateWhenAmountIsPositive()
    {
        var volume = 1;
        var volumeAmount = VolumeAmount.From(volume);
        
        Assert.Equal(volume, volumeAmount.Value);
    }
    
    [Fact]
    public void CreateWhenAmountIsZero()
    {
        var volume = 0;
        var volumeAmount = VolumeAmount.From(volume);
        
        Assert.Equal(volume, volumeAmount.Value);
    }
    
    [Fact]
    public void ThrowWhenNotANumber()
    {
        Assert.Throws<ValueObjectValidationException>(() => VolumeAmount.From(double.NaN));
    }
}