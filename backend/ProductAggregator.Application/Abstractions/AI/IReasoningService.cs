namespace ProductAggregator.Application.Abstractions.AI;

public interface IReasoningService<TRequest, TResponse> 
where TRequest : class  
where TResponse : class
{
    Task<TResponse> DecideMatchAsync(TRequest request, CancellationToken cancellationToken = default);
}