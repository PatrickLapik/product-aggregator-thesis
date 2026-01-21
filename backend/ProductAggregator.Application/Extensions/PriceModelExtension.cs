using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Extensions;

public static class PriceModelExtension
{
    public static Price ToPriceAggregate(
        this PriceModel model,
        VendorId vendorId,
        ProductId productId
    )
    {
        var priceId = PriceId.From(Guid.NewGuid());

        return new(
            priceId,
            vendorId,
            productId,
            PriceBaseAmount.From(model.Amount),
            UnitPrice.From(model.UnitPrice),
            PriceMultiplier.From(model.PriceMulitplier),
            model.PriceType,
            DateTime.UtcNow
        );
    }
}
