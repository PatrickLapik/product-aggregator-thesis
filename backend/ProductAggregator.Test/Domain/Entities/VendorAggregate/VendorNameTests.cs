using ProductAggregator.Domain.Entities.VendorAggregate;
using Vogen;

namespace ProductAggregator.Test.Domain.Entities.VendorAggregate;

public class VendorNameShould
{
    [Fact]
    public void CreateFromValidName()
    {
        var name = "Rimi"; 
        
        var vendorName = VendorName.From(name);
        
        Assert.Equal(name, vendorName.Value);
    }
    
    [Fact]
    public void ThrowWhenEmptyString()
    {
        var name = " ";    
        
        Assert.Throws<ValueObjectValidationException>(() => VendorName.From(name));
    }
    
    [Fact]
    public void BeTrimmed()
    {
        var name = " Selver   ";
        
        var vendorName = VendorName.From(name);
        
        Assert.Equal("Selver", vendorName.Value);
    }
}