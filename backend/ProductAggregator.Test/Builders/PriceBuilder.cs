using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class PriceBuilder
{
    PriceId Id = PriceId.From(Guid.NewGuid());
    ProductId ProductId = ProductId.From(Guid.NewGuid());
    VendorId VendorId = VendorId.From(Guid.NewGuid());
    PriceAmount Amount = PriceAmount.From(12.00m);
    PriceMultiplier PriceMultiplier = PriceMultiplier.From(0.90m);
    PriceType Type = PriceType.Regular;
    DateTime ValidFrom = DateTime.UtcNow;
    DateTime? ValidTo = null;
    
    public PriceBuilder WithId(Guid id)
    {
        Id = PriceId.From(id);
        return this;
    }

    public PriceBuilder WithProductId(Guid id)
    {
        ProductId = ProductId.From(id);
        return this;
    }

    public PriceBuilder WithVendorId(Guid id)
    {
        VendorId = VendorId.From(id);
        return this;
    }
    
    public PriceBuilder WithPriceAmount(decimal value)
    {
        Amount = PriceAmount.From(value);
        return this;
    }
    
    public PriceBuilder WithPriceMultiplier(decimal value)
    {
        PriceMultiplier = PriceMultiplier.From(value);
        return this;
    }

    public PriceBuilder WithType(PriceType value)
    {
        Type = value;
        return this;
    }
    
    public PriceBuilder WithValidFrom(DateTime value)
    {
        ValidFrom = value;
        return this;
    }

    public PriceBuilder WithValidTo(DateTime? value)
    {
        ValidTo = value;
        return this;
    }
    
    public Price Build()
    {
        return new Price(
            Id,
            VendorId,
            ProductId,
            Amount,
            PriceMultiplier,
            Type,
            ValidFrom,
            ValidTo
        );
    }
}