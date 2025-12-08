using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.Entities.ProductAggregate;

public class Product : IAggregateRoot
{
    private Product() {}
    
    public Product(ProductId id, Ean? ean)
    {
        Id = id;
        Ean = ean;
    }
    
    public ProductId Id { get; private set; }
    
    public Ean? Ean { get; private set; }
}