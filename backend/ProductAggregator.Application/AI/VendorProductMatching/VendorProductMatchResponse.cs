namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductMatchResponse(
    Guid? ProductId,
    string Reasoning
);