using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Api.PreProcessors;
using ProductAggregator.Application.Features.ShoppingCartItems.Commands.Update;

namespace ProductAggregator.Api.Endpoints.ShoppingCartItem.Put;

[DisplayName("UpdateShoppingCartItemRequest")]
public class UpdateItemRequest
{
    public Guid ItemId { get; init; }
    public decimal Quantity { get; init; }
}

public class UpdateItemEndpoint(IMediator mediator) : Endpoint<UpdateItemRequest>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Put(EndpointPath.CartItem);
        Options(s =>
        {
            s.WithName("UpdateShoppingCartItem")
                .WithSummary("Update quantity of a shopping cart item");
        });
        PreProcessor<CartPreProcessor<UpdateItemRequest>>();
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateItemRequest req, CancellationToken ct)
    {
        var command = new UpdateCommand(req.ItemId, req.Quantity);

        await _mediator.Send(command, ct);

        await Send.OkAsync(cancellation: ct);
    }
}
