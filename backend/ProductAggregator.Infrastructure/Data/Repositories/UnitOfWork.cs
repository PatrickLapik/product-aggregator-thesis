using MediatR;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context, IPublisher publisher) : IUnitOfWork
{
    private readonly List<AggregateRoot> _aggregates = [];
    private readonly AppDbContext _db = context;
    private readonly IPublisher _publisher = publisher;

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        // await AddDomainEventsToOutbox();
        await PublishDomainEvents();
        await _db.SaveChangesAsync(cancellationToken);
    } 
    
    public void TrackAggregate(AggregateRoot aggregate)
    {
        if (!_aggregates.Contains(aggregate))
            _aggregates.Add(aggregate);
    }
    
    private async Task PublishDomainEvents()
    {
        var events = _aggregates
            .SelectMany(a => a.DomainEvents) 
            .ToList();
        
        foreach (var e in events)
        {
            await _publisher.Publish(e); 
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