using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Domain.Entities.UnitAmountAggregate;

public class UnitAmount : AggregateRoot
{
    private UnitAmount() { }

    public UnitAmount(
        UnitAmountId id,
        PriceId priceId,
        MeasurementUnitId measurementUnitId,
        UnitAmountValue? amount = null
    )
    {
        Id = id;
        PriceId = priceId;
        MeasurementUnitId = measurementUnitId;
        Amount = amount;
    }

    public UnitAmountId Id { get; private set; }
    public PriceId PriceId { get; private set; }
    public MeasurementUnitId MeasurementUnitId { get; private set; }
    public UnitAmountValue? Amount { get; private set; }
}
