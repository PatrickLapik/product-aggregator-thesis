using ProductAggregator.Domain.Entities.ProductAggregate;
using Vogen;

namespace ProductAggregator.Test.Domain.Entities.ProductAggregate;

public class EANShould
{
    [Fact]
    public void ThrowWhenEmptyString()
    {
        Assert.Throws<ValueObjectValidationException>(() => Ean.From("   "));
    }
    
    [Fact]
    public void ThrowWhenStringContainsNonDigits()
    {
        Assert.Throws<ValueObjectValidationException>(() => Ean.From("Hello World"));
    }
    
    [Fact]
    public void ThrowWhenStringIsLongerThan13Digits()
    {
        Assert.Throws<ValueObjectValidationException>(() => Ean.From("12345678910114"));
    }
    
    [Fact]
    public void ThrowWhenInvalidCheckSum()
    {
        Assert.Throws<ValueObjectValidationException>(() => Ean.From("1234567891011"));
    }
    
    [Fact]
    public void CreateWhenValidCheckSum()
    {
        var validEAN = "4742870010944";    
        
        var ean = Ean.From(validEAN);
        
        Assert.Equal(validEAN, ean.Value);
    }
}