using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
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
        var priceId = PriceId.From(Guid.NewGuid());

        var unitAmount = new UnitAmount(
            UnitAmountId.From(Guid.NewGuid()),
            priceId,
            MeasurementUnitId.From(Guid.Parse("10000000-0000-0000-0000-000000000001")),
            null
        );

        // TODO UPDATE THIS SHIT
        return new(
            priceId,
            vendorId,
            productId,
            unitAmount,
            PriceBaseAmount.From(model.Amount),
            UnitPrice.From(1m),
            PriceMultiplier.From(model.PriceMulitplier),
            model.PriceType,
            PricingType.Package,
            DateTime.UtcNow
        );
    }
}
