using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class ProductBuilder
{
    ProductId Id = ProductId.From(Guid.NewGuid());
    Ean Ean = Ean.From("4006381333931");

    public ProductBuilder WithId(Guid id)
    {
        Id = ProductId.From(id);
        return this;
    }

    public ProductBuilder WithEan(string ean)
    {
        Ean = Ean.From(ean);
        return this;
    }

    public Product Build()
    {
        return new Product(
            Id,
            Ean
        );
    }
}