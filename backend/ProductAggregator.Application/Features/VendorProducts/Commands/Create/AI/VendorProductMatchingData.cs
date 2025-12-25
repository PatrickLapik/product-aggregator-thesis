namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public sealed class VendorProductMatchingData
{
    public CreateVendorProductModel Target { get; set; } = null!; 
    public List<VendorProductContext> Canditates { get; set; } = null!;
}