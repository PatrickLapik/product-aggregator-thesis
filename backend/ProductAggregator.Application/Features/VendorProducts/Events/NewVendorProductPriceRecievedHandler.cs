using MediatR;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.PriceAggregate.Events;

namespace ProductAggregator.Application.Features.VendorProducts.Events;

public class NewVendorProductPriceRecievedHandler(IPriceRepository priceRepository)
    : INotificationHandler<NewVendorProductPriceRecieved>
{
    public async Task Handle(NewVendorProductPriceRecieved @event, CancellationToken cancellationToken)
    {
        var currentPrice = await priceRepository
            .GetCurrentPriceAsync(@event.Price.VendorId, @event.Price.ProductId, cancellationToken);

        currentPrice.Expire();
        
        await priceRepository.UpdateAsync(currentPrice, cancellationToken);
        
        await priceRepository.CreateAsync(@event.Price);
    }
}