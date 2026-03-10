using ProductAggregator.Application.Events.VendorProducts;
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

        decimal multiplier =
            model.Amount > 0 ? Math.Round(model.FinalAmount / model.Amount, 5) : 1m;

        decimal unitPrice = Math.Round(model.UnitPrice / multiplier, 2);

        return new(
            priceId,
            vendorId,
            productId,
            PriceBaseAmount.From(model.Amount),
            UnitPrice.From(unitPrice),
            PriceMultiplier.From(multiplier),
            model.PriceType,
            DateTime.UtcNow
        );
    }
}
