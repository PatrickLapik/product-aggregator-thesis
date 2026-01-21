using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Application.AI.VendorProductParsing;

public record VendorProductPriceParsingResponse(
    decimal Price,
    decimal FullPrice,
    decimal FullUnitPrice,
    PriceType PriceType
);
