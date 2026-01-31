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

        decimal multiplier =
            model.Amount > 0 ? Math.Round(model.FinalAmount / model.Amount, 5) : 1m;

        return new(
            priceId,
            vendorId,
            productId,
            PriceBaseAmount.From(model.Amount),
            UnitPrice.From(model.UnitPrice),
            PriceMultiplier.From(multiplier),
            model.PriceType,
            DateTime.UtcNow
        );
    }
}
