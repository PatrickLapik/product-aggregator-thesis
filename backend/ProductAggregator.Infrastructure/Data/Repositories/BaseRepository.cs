using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public abstract class BaseRepository<TAggregate>(IUnitOfWork uow)
    where TAggregate : IAggregateRoot
{
    protected readonly IUnitOfWork _uow = uow;
    protected TAggregate Track(TAggregate aggregate)
    {
        _uow.TrackAggregate(aggregate); 
        return aggregate;
    }    
}