namespace ProductAggregator.Domain.Abstractions;

public interface IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    public void AddApplicationEvent(IApplicationEvent @event);
    IReadOnlyCollection<IApplicationEvent> ApplicationEvents { get; }
}
