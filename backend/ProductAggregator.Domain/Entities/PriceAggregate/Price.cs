using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.PriceAggregate.Events;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Exceptions;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

public class Price : AggregateRoot
{
    private PriceId priceId;
    private VendorId vendorId;
    private ProductId productId;
    private PriceBaseAmount priceBaseAmount;
    private PriceMultiplier priceMultiplier;
    private PriceType priceType;
    private PricingType package;
    private DateTime utcNow;

    private Price() { }

    public Price(
        PriceId id,
        VendorId vendorId,
        ProductId productId,
        PriceBaseAmount baseAmount,
        UnitPrice unitPrice,
        PriceMultiplier discountMultiplier,
        PriceType priceType,
        PricingType pricingType,
        DateTime validFrom,
        DateTime? validTo = null
    )
    {
        if (validTo.HasValue && validFrom > validTo)
            throw new DomainException(
                "The end date (ValidTo) must be later than the start date (ValidFrom)."
            );

        Id = id;
        VendorId = vendorId;
        ProductId = productId;
        BaseAmount = baseAmount;
        UnitPrice = unitPrice;
        DiscountMultiplier = discountMultiplier;
        PriceType = priceType;
        PricingType = pricingType;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public Price(PriceId priceId, VendorId vendorId, ProductId productId, PriceBaseAmount priceBaseAmount, PriceMultiplier priceMultiplier, PriceType priceType, PricingType package, DateTime utcNow)
    {
        this.priceId = priceId;
        this.vendorId = vendorId;
        this.productId = productId;
        this.priceBaseAmount = priceBaseAmount;
        this.priceMultiplier = priceMultiplier;
        this.priceType = priceType;
        this.package = package;
        this.utcNow = utcNow;
    }

    public PriceId Id { get; private set; }
    public VendorId VendorId { get; private set; }
    public ProductId ProductId { get; private set; }
    public PriceBaseAmount BaseAmount { get; private set; }
    public UnitPrice UnitPrice { get; private set; }
    public PriceMultiplier DiscountMultiplier { get; private set; }
    public PriceType PriceType { get; private set; }
    public PricingType PricingType { get; private set; }
    public DateTime ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }

    public Price MarkAsCurrentPrice()
    {
        Raise(new NewVendorProductPriceRecieved(this));
        return this;
    }

    public bool IsSameAs(Price other)
    {
        return BaseAmount == other.BaseAmount
            && DiscountMultiplier == other.DiscountMultiplier
            && PriceType == other.PriceType;
    }

    public Price Expire()
    {
        ValidTo = DateTime.UtcNow;
        return this;
    }
}
