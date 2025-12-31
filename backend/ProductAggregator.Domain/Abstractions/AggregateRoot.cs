using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Domain.Abstractions;

public abstract class AggregateRoot : IAggregateRoot
{
    private readonly List<IDomainEvent> _events = [];
    public void Raise(IDomainEvent e) => _events.Add(e);

    [MapperIgnore]
    public IReadOnlyList<IDomainEvent> DomainEvents => _events;
    public void ClearDomainEvents() => _events.Clear();
}