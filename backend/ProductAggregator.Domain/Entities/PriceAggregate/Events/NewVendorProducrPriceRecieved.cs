using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Domain.Entities.PriceAggregate.Events;

public record NewVendorProductPriceRecieved(
    Price Price
) : IDomainEvent;