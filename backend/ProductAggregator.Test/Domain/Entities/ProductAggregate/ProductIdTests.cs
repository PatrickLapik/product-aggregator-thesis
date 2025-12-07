using ProductAggregator.Domain.Entities.ProductAggregate;
using Vogen;

namespace ProductAggregator.Test.Domain.Entities.ProductAggregate;

public class ProductIdShould
{
    [Fact]    
    public void CreateFromValidGuid()
    {
        var guid = Guid.NewGuid();
        
        var productId = ProductId.From(guid);
        
        Assert.Equal(guid, productId.Value);
    }
    
    [Fact]
    public void ThrowWhenEmptyGuid()
    {
        Assert.Throws<ValueObjectValidationException>(() => ProductId.From(Guid.Empty));     
    }
}