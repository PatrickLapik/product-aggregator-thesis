using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;

namespace ProductAggregator.Application.Extensions;

public static class PriceModelExtension
{
    public static Price ToPriceAggregate(
        this PriceModel model,
        VendorId vendorId,
        ProductId productId
    )
    {
        return new(
            PriceId.From(Guid.NewGuid()),
            vendorId,
            productId,
            PriceBaseAmount.From(model.Amount),
            UnitPrice.From(1m),
            PriceMultiplier.From(model.PriceMulitplier),
            model.PriceType,
            PricingType.Package,
            DateTime.UtcNow
        );
    }
}
