namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductContext(
    Guid VendorId,
    Guid ProductId,
    string Title,
    string Description,
    double BaseAmount,
    string MeasurementUnit,
    double MeasurementAmount,
    decimal Rank,
    decimal SemanticRank,
    decimal TitleRank,
    decimal DescriptionRank
);

public record VendorProductContextResponse(List<VendorProductContext> Candidates);
