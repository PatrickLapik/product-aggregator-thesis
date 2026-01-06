namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductContext(
    Guid VendorId,
    Guid ProductId,
    string Title,
    string Description,
    int UnitPrice,
    string Unit,
    double Volume,
    double Rank
);

public record VendorProductContextResponse(
    List<VendorProductContext> Candidates
);