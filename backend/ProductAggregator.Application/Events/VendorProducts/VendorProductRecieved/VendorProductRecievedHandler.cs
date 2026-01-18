using MediatR;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public class VendorProductRecievedHandler() : INotificationHandler<VendorProductRecievedEvent>
{
    public Task Handle(VendorProductRecievedEvent notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
