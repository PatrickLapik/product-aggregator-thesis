using MediatR;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler() : IRequestHandler<CreateVendorProductCommand>
{
    public async Task Handle(CreateVendorProductCommand command, CancellationToken cancellationToken)
    {

    }
}