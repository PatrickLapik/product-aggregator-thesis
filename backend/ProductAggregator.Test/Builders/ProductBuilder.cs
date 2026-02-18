using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class ProductBuilder
{
    ProductId Id = ProductId.From(Guid.NewGuid());
    Ean? EAN = Ean.From("4006381333931");
    ProductMeta? ProductMeta = null;
    ProductNutrition? ProductNutrition = null;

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

    public ProductBuilder WithMeta(ProductMeta? meta)
    {
        ProductMeta = meta is null ? null : meta;
        return this;
    }

    public ProductBuilder WithNutrition(ProductNutrition? nutrition)
    {
        ProductNutrition = nutrition is null ? null : nutrition;
        return this;
    }

    public Product Build()
    {
        return new Product(Id, EAN, ProductMeta, ProductNutrition);
    }
}
