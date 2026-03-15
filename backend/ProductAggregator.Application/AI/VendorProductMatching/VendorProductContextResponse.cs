namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductContext(
    Guid VendorId,
    Guid ProductId,
    string Title,
    string Description,
    double BaseAmount,
    string MeasurementUnit,
    double? MeasurementAmount,
    decimal Rank,
    decimal RawSemanticDistance,
    decimal RawTitleScore,
    decimal RawDescriptionScore,
    double? Fat,
    double? SaturatedFat,
    double? Carbohydrates,
    double? Sugars,
    double? Fiber,
    double? Proteins,
    double? Salt,
    double? Sodium,
    double? Alcohol,
    double? Calories,
    string? ImageKey
);

public record VendorProductContextResponse(List<VendorProductContext> Candidates);
