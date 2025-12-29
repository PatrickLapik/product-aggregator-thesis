namespace ProductAggregator.Domain.Abstractions;

public interface IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    public void TrackAggregate(IAggregateRoot aggregateRoot);
}