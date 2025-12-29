using System.Text.Json;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly List<AggregateRoot> _aggregates = []; 
    private readonly AppDbContext _db = context;

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await AddDomainEventsToOutbox();
        await _db.SaveChangesAsync(cancellationToken);
    } 
    
    public void TrackAggregate(AggregateRoot aggregate)
    {
        if (!_aggregates.Contains(aggregate))
            _aggregates.Add(aggregate);
    }
    
    private async Task AddDomainEventsToOutbox()
    {
        var events = _aggregates
            .SelectMany(a => a.DomainEvents)
            .ToList();
        
        var currentTime = DateTime.UtcNow;

        foreach (var e in events)
        {
            var type = e.GetType().FullName ?? throw new InvalidOperationException("Unknown Domain Event Raised");

            await _db.OutboxMessages
                .AddAsync(new OutboxMessagesEF
                {
                    Id = Guid.NewGuid(),
                    Type = type,
                    Content = JsonSerializer.Serialize(e),
                    OccuredOn = currentTime
                });
        }
    }
}