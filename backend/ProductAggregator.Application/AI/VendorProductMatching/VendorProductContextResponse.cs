namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductContext(
    Guid VendorId,
    Guid ProductId,
    string Title,
    string Description,
    double BaseAmount,
    string MeasurementUnit,
    double MeasurementAmount,
    double Rank
);

public record VendorProductContextResponse(List<VendorProductContext> Candidates);
