using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Dtos.Common;

namespace ProductAggregator.Api.Endpoints.VendorProducts.Create;

public class CreateVendorProductEndpoint(IMediator mediator) : EndpointWithMapper<CreateVendorProductRequest, CreateVendorProductMapper>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Post("/vendors/{VendorId}/products");
        AllowAnonymous();
        
        Summary(s =>
        {
            s.Summary = "Creates a new vendor product resource";
            s.Description = "Creates a new vendor prodcut resource. Runs an AI matching workflow when new vendor product gets added, uploads media. When vendor product is found by sku, updates only price.";
            s.Response<ValidationProblemResponse>(400, "Validation errors");
        });
    }
    
    public override async Task HandleAsync(CreateVendorProductRequest req, CancellationToken cancellationToken)
    {
        var command = Map.ToCommand(req);
        
        await _mediator.Send(command, cancellationToken);
        
        await Send.OkAsync(cancellation: cancellationToken);
    }
}