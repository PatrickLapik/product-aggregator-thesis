using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context, IPublisher publisher) : IUnitOfWork
{
    private readonly AppDbContext _db = context;
    private readonly IPublisher _publisher = publisher;
    private readonly List<IApplicationEvent> _applicationEvents = [];
    public IReadOnlyCollection<IApplicationEvent> ApplicationEvents => _applicationEvents;

    public void AddApplicationEvent(IApplicationEvent @event) => _applicationEvents.Add(@event);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await PublishDomainEvents();
        await AddApplicationEventsToOutbox();
        await _db.SaveChangesAsync(cancellationToken);
    } 
    
    private async Task PublishDomainEvents()
    {
        var events = _db
            .ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(a => a.Entity.DomainEvents)
            .ToList();
        
        foreach (var e in events)
        {
            await _publisher.Publish(e); 
        }
    }
    
    private async Task AddApplicationEventsToOutbox()
    {
        var currentTime = DateTime.UtcNow;

        foreach (var e in ApplicationEvents)
        {
            var type = e.GetType();

            await _db.OutboxMessages      
                .AddAsync(new OutboxMessagesEF
                {
                    Id = Guid.NewGuid(),
                    Type = type.FullName!,
                    Content = JsonSerializer.Serialize(e, type),
                    OccuredOn = currentTime
                });
        }
    }
}