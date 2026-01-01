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
    private readonly List<IIntegrationEvent> _integrationEvents = [];
    public IReadOnlyCollection<IIntegrationEvent> IntegrationEvents => _integrationEvents;

    public void AddIntegrationEvent(IIntegrationEvent @event) => _integrationEvents.Add(@event);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await PublishDomainEvents();
        await AddIntegrationEventsToOutbox();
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
    
    private async Task AddIntegrationEventsToOutbox()
    {
        var currentTime = DateTime.UtcNow;

        foreach (var e in IntegrationEvents)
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
    
    // private async Task AddDomainEventsToOutbox()
    // {
    //     var events = _aggregates
    //         .SelectMany(a => a.DomainEvents)
    //         .ToList();
        
    //     var currentTime = DateTime.UtcNow;

    //     foreach (var e in events)
    //     {
    //         var type = e.GetType().FullName ?? throw new InvalidOperationException("Unknown Domain Event Raised");
            
    //         var serializedContent = JsonSerializer.Serialize(e, e.GetType());

    //         await _db.OutboxMessages
    //             .AddAsync(new OutboxMessagesEF
    //             {
    //                 Id = Guid.NewGuid(),
    //                 Type = type,
    //                 Content = serializedContent,
    //                 OccuredOn = currentTime
    //             });
    //     }
    // }
}