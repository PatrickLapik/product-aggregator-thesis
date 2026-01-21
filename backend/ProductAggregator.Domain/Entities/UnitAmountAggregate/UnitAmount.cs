using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.UnitAmountAggregate;

public class UnitAmount : AggregateRoot
{
    private UnitAmount() { }

    public UnitAmount(
        UnitAmountId id,
        ProductId productId,
        MeasurementUnitId measurementUnitId,
        UnitAmountValue? amount = null
    )
    {
        Id = id;
        ProductId = productId;
        MeasurementUnitId = measurementUnitId;
        Amount = amount;
    }

    public UnitAmountId Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public MeasurementUnitId MeasurementUnitId { get; private set; }
    public UnitAmountValue? Amount { get; private set; }
}
