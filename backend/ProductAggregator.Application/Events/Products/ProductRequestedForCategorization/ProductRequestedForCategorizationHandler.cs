using MediatR;

namespace ProductAggregator.Application.Events.Products.ProductRequestedForCategorization;

public class ProductRequestedForCategorizationHandler()
    : INotificationHandler<ProductRequestedForCategorizationEvent>
{
    public Task Handle(
        ProductRequestedForCategorizationEvent notification,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}
