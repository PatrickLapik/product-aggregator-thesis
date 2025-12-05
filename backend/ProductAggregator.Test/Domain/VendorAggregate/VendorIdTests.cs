using System.Runtime.InteropServices.Marshalling;
using ProductAggregator.Domain.VendorAggregate;
using Vogen;

namespace ProductAggregator.Test.Domain.VendorAggregate;

public class VendorIdShould
{
    [Fact]
    public void CreateFromValidGuid()
    {
        var guid = Guid.NewGuid(); 
        
        var vendorId = VendorId.From(guid); 
        
        Assert.Equal(guid, vendorId.Value);
    }
    
    [Fact]
    public void ThrowWhenGuidIsEmpty()
    {
        Assert.Throws<ValueObjectValidationException>(() => VendorId.From(Guid.Empty));
    }
}