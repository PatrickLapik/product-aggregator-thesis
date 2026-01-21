using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class MeasurementUnitRepository(AppDbContext context) : IMeasurementUnitRepository
{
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
