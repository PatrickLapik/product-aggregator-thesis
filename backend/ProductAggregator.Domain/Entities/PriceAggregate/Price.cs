using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.PriceAggregate.Events;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Exceptions;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

public class Price : AggregateRoot
{
    private Price() {}

    public Price(
        PriceId id,
        VendorId vendorId,
        ProductId productId,
        PriceAmount amount,
        PriceMultiplier priceMultiplier,
        PriceType type,
        DateTime validFrom,
        DateTime? validTo = null
        )
    {
        if (validTo.HasValue && validFrom > validTo)
            throw new DomainException("The end date (ValidTo) must be later than the start date (ValidFrom).");

        Id = id;
        VendorId = vendorId;   
        ProductId = productId;
        Amount = amount;
        PriceMultiplier = priceMultiplier;
        Type = type;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public PriceId Id { get; private set; }
    public VendorId VendorId { get; private set; }
    public ProductId ProductId { get; private set; }
    public PriceAmount Amount { get; private set; }    
    public PriceMultiplier PriceMultiplier { get; private set; }
    public PriceType Type { get; private set; }
    public DateTime ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }
    
    public Price MarkAsCurrentPrice()
    {
        Raise(new NewVendorProductPriceRecieved(this));
        return this;
    }
    
    public bool IsSameAs(Price other)
    {
        return 
            Amount == other.Amount &&
            PriceMultiplier == other.PriceMultiplier &&
            Type == other.Type;
    }
    
    public Price Expire() 
    {
        ValidTo = DateTime.UtcNow;
        return this;
    }
}