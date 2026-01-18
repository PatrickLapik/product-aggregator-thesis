using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Application.AI.VendorProductParsing;

public record VendorProductPriceParsingResponse(
    decimal Amount,
    decimal FullAmount,
    PriceType PriceType
);
