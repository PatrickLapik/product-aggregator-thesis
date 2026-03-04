using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IMeasurementUnitRepository
{
    Task<MeasurementUnit?> GetByUnitAsync(Unit unit, CancellationToken cancellationToken = default);
    Task<MeasurementUnit?> GetByIdAsync(
        MeasurementUnitId id,
        CancellationToken cancellationToken = default
    );
}
