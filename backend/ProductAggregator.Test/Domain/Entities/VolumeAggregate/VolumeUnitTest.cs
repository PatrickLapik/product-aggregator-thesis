using Vogen;

namespace ProductAggregator.Test.Domain.Entities.VolumeAggregate;

public class VolumeUnitShould
{
    [Fact]    
    public void ThrowWhenUnitIsEmptyString()
    {
        Assert.Throws<ValueObjectValidationException>(() => VolumeUnit.From(""));
    }
    
    [Fact]
    public void ThrowWhenInvalidUnit()
    {
        Assert.Throws<ValueObjectValidationException>(() => VolumeUnit.From("Mg"));
    }
    
    [Fact]
    public void CreateWhenValidUnit()
    {
        var unit = "ml";
        var volumeUnit = VolumeUnit.From(unit);
        Assert.Equal(unit, volumeUnit.Value);
    }
}