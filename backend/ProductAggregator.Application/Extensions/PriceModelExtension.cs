using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Extensions;

public static class PriceModelExtension
{
    public static Price ToPriceAggregate(
        this PriceModel model,
        VendorId vendorId,
        ProductId productId,
        MeasurementUnitId measurementUnitId,
        UnitPrice unitPrice
    )
    {
        var priceId = PriceId.From(Guid.NewGuid());

        var unitAmount = new UnitAmount(
            UnitAmountId.From(Guid.NewGuid()),
            priceId,
            measurementUnitId,
            UnitAmountValue.From(model.UnitAmount)
        );

        return new(
            priceId,
            vendorId,
            productId,
            unitAmount,
            PriceBaseAmount.From(model.Amount),
            unitPrice,
            PriceMultiplier.From(model.PriceMulitplier),
            model.PriceType,
            DateTime.UtcNow
        );
    }
}
