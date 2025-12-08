using ProductAggregator.Test.Builders;

namespace ProductAggregator.Test.Domain.Entities.ProductAggregate;

public class ProdcutShould
{
    [Fact]
    public void CreateWhenValidGuidAndEan()
    {
        var guid = Guid.NewGuid();

        var product = new ProductBuilder()
            .WithId(guid).Build(); 
        
        Assert.Equal(guid, product.Id.Value);
    }
    
    [Fact]
    public void CreateWhenEmptyEan()
    {
        var guid = Guid.NewGuid();

        var product = new ProductBuilder()
            .WithId(guid)
            .WithEan(null)
            .Build();
        
        Assert.Equal(guid, product.Id.Value);
        Assert.Null(product.Ean);
    }
}