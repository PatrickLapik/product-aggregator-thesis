namespace ProductAggregator.Domain.Abstractions.AI;

public interface IReasoningService<TRequest, TResponse>
{
    Task<TResponse> DecideMatchAsync(TRequest request, CancellationToken cancellationToken = default);
}