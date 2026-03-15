using ProductAggregator.Application.Events.VendorProducts;

namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductMatchRequest(
    VendorProductModel Target,
    VendorProductContextResponse VendorProductContext,
    decimal ManualMatchScore
);
