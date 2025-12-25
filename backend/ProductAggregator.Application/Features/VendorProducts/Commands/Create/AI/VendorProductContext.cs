namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record VendorProductContext(
    Guid ProductId,
    string VendorId,
    string Title,
    string Description,
    int UnitPrice,
    string Unit,
    double Volume
);