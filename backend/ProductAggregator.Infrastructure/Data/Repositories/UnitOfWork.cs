using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly List<IAggregateRoot> _aggregates = []; 

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    } 
    
    public void TrackAggregate(IAggregateRoot aggregate)
    {
        if (!_aggregates.Contains(aggregate))
            _aggregates.Add(aggregate);
    }
}