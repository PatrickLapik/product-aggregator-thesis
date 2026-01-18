namespace ProductAggregator.Domain.Abstractions;

public abstract class AggregateRoot : IAggregateRoot
{
    private readonly List<IDomainEvent> _events = [];

    public void Raise(IDomainEvent e) => _events.Add(e);

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _events;

    public void ClearDomainEvents() => _events.Clear();
}
