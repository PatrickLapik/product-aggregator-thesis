namespace ProductAggregator.Domain.Abstractions;

public interface IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    public void AddIntegrationEvent(IIntegrationEvent @event);
    IReadOnlyCollection<IIntegrationEvent> IntegrationEvents { get; }
}