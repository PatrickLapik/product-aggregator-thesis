using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class MeasurementUnitRepository(AppDbContext context) : IMeasurementUnitRepository
{
    public Task<MeasurementUnit?> GetByIdAsync(
        MeasurementUnitId id,
        CancellationToken cancellationToken = default
    )
    {
        return context.MeasurementUnits.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<MeasurementUnit?> GetByUnitAsync(
        Unit unit,
        CancellationToken cancellationToken = default
    )
    {
        return await context.MeasurementUnits.FirstOrDefaultAsync(
            m => m.Unit == unit,
            cancellationToken
        );
    }
}
