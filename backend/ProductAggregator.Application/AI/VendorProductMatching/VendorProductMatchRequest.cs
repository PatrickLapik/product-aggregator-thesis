using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductMatchRequest(
    VendorProductModel Target,
    List<VendorProductContext> Candidates
);