using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class ProductBuilder
{
    ProductId Id = ProductId.From(Guid.NewGuid());
    Ean? EAN = Ean.From("4006381333931");

    public ProductBuilder WithId(Guid id)
    {
        Id = ProductId.From(id);
        return this;
    }

    public ProductBuilder WithEan(string? ean)
    {
        EAN = ean is null ? null : Ean.From(ean);
        return this;
    }

    public Product Build()
    {
        return new Product(
            Id,
            EAN
        );
    }
}