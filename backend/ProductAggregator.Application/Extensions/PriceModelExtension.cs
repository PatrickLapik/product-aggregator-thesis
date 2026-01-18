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
            PriceAmount.From(model.Amount),
            PriceMultiplier.From(model.PriceMulitplier),
            model.PriceType,
            DateTime.UtcNow
        );
    }
}
