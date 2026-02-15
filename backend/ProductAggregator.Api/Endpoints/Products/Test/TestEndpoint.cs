using FastEndpoints;
using MediatR;
using ProductAggregator.Application.Events.Products.ProductRequestedForCategorization;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Api.Endpoints.Products.Test;

public class TestEndpoint(IMediator publisher) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/test");
        AllowAnonymous();
    }

    private readonly List<Guid> testProductIds =
    [
        Guid.Parse("bf69edb4-1893-4b65-95de-87dba689a3ba"),
        Guid.Parse("02417547-8e40-4dec-a93a-488abdf06a6d"),
        Guid.Parse("6454fb5b-1c75-4b0b-8edd-8d02540a02f9"),
        Guid.Parse("6a41116d-372d-4550-ac9b-b0dc6755bb9e"),
        Guid.Parse("05a231aa-e442-4783-a850-49329bcf07bf"),
        Guid.Parse("54173385-9f2d-4949-bd56-30ae8f555b3c"),
        Guid.Parse("009c94ff-e20b-4ab5-9d43-5a7a4cf9bfb9"),
        Guid.Parse("064067d3-7ae3-4be5-bd02-7a26a309b9a9"),
        Guid.Parse("ba9e1b22-fa4a-4f4a-bcc8-ef08f26406d3"),
    ];

    public override async Task HandleAsync(CancellationToken ct)
    {
        foreach (var productId in testProductIds)
        {
            await publisher.Publish(
                new ProductRequestedForCategorizationEvent(ProductId.From(productId)),
                ct
            );
        }
        await Send.OkAsync("Command published", cancellation: ct);
    }
}
