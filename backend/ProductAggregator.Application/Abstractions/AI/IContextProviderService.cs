namespace ProductAggregator.Application.Abstractions.AI;

public interface IContextProviderService<TRequest, TResponse>
{
    Task<TResponse> GetContextAsync(
        TRequest vendorProduct,
        CancellationToken cancellationToken = default
    );
}
