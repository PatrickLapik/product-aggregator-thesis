using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

namespace ProductAggregator.Infrastructure.Services.AI;

public class ReasoningService : IReasoningService<VendorProductMatchingData, VendorProductMatchResponse>
{
    public async Task<VendorProductMatchResponse> DecideMatchAsync(VendorProductMatchingData data, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    } 
}