namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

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