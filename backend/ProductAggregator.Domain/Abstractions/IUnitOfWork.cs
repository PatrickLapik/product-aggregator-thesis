namespace ProductAggregator.Domain.Abstractions;

public interface IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    public void AddApplicationEvent(IApplicationEvent @event);
    public void CreateEventsSavepoint(string name);
    public void RollbackToEventsSavepoint(string name);
    IReadOnlyCollection<IApplicationEvent> ApplicationEvents { get; }
}
