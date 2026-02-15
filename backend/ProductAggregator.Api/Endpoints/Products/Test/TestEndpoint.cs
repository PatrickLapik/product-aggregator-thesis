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
        Guid.Parse("c437d525-be19-4560-a53c-5e0a505a04c7"),
        Guid.Parse("047da189-078d-4eed-b513-4e2462a3a817"),
        Guid.Parse("81e325ad-fca1-408a-b03c-92c4bee1710d"),
        Guid.Parse("55a0972c-3190-4f96-a36c-9c416faabacf"),
        Guid.Parse("c4c51d77-0fc4-4250-91da-9220e24f7ff1"),
        Guid.Parse("6de3953f-bb74-426f-9486-e6839ccbfbf7"),
        Guid.Parse("0c40ff88-a31e-408b-8cda-4fc3c83f8888"),
        Guid.Parse("386d9b08-05bd-47e2-96f9-4bbd08ec6218"),
        Guid.Parse("59e3c18d-51dd-4a1a-b6cd-d38d367d1704"),
        Guid.Parse("09a19f3b-6694-4873-b484-e308a693c612"),
        Guid.Parse("13830037-d13c-40f3-a2ac-5893818478ce"),
        Guid.Parse("b594792c-2548-45ab-82e2-b17937253582"),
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
