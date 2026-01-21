using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Test.Builders;

public class PriceBuilder
{
    PriceId Id = PriceId.From(Guid.NewGuid());
    ProductId ProductId = ProductId.From(Guid.NewGuid());
    VendorId VendorId = VendorId.From(Guid.NewGuid());
    UnitAmount UnitAmount = new(
        UnitAmountId.From(Guid.NewGuid()),
        PriceId.From(Guid.NewGuid()),
        MeasurementUnitId.From(Guid.NewGuid()),
        null
    );

    PriceBaseAmount Amount = PriceBaseAmount.From(12.00m);
    PriceMultiplier PriceMultiplier = PriceMultiplier.From(0.90m);
    UnitPrice UnitPrice = UnitPrice.From(15.00m);
    PriceType PriceType = PriceType.Regular;
    PricingType PricingType = PricingType.PerUnit;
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

    public PriceBuilder WithPriceBaseAmount(decimal value)
    {
        Amount = PriceBaseAmount.From(value);
        return this;
    }

    public PriceBuilder WithPriceMultiplier(decimal value)
    {
        PriceMultiplier = PriceMultiplier.From(value);
        return this;
    }

    public PriceBuilder WithPriceType(PriceType value)
    {
        PriceType = value;
        return this;
    }

    public PriceBuilder WithPricingType(PricingType value)
    {
        PricingType = value;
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
            UnitAmount,
            Amount,
            UnitPrice,
            PriceMultiplier,
            PriceType,
            PricingType,
            ValidFrom,
            ValidTo
        );
    }
}
