using ProductAggregator.Domain.VendorAggregate;
using ProductAggregator.Test.Builder;
using Vogen;

namespace ProductAggregator.Test.Domain.VendorAggregate;

public class VendorAggreateShould
{
    [Fact]
    public void CreateFromValidValues()
    {
        var guid = Guid.NewGuid();

        var vendor = new VendorBuilder()
            .WithId(guid)
            .Build();
        
        Assert.Equal(guid, vendor.Id.Value);
    }
    
    [Fact]
    public void ThrowWhenIdIsEmpty() 
    {
        Assert.Throws<ValueObjectValidationException>(() => 
            new VendorBuilder()
                .WithId(Guid.Empty) 
                .Build());
    }
}