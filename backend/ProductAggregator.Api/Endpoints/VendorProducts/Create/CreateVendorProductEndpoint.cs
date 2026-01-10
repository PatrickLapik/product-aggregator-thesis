using FastEndpoints;
using MediatR;

namespace ProductAggregator.Api.Endpoints.VendorProducts.Create;

public class CreateVendorProductEndpoint(IMediator mediator) : EndpointWithMapper<CreateVendorProductRequest, CreateVendorProductMapper>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Post("/vendors/{VendorId}/products");
        AllowAnonymous();
    }
    
    public override async Task HandleAsync(CreateVendorProductRequest req, CancellationToken cancellationToken)
    {
        var command = Map.ToCommand(req);
        
        await _mediator.Send(command, cancellationToken);
        
        await Send.OkAsync(cancellation: cancellationToken);
    }
}