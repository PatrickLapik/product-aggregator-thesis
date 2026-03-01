using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Accessors;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Api.PreProcessors;
using ProductAggregator.Application.Features.ShoppingCart.Commands.RemoveItem;

namespace ProductAggregator.Api.Endpoints.ShoppingCart.Delete;

public class RemoveItemRequest
{
    public Guid ItemId { get; init; }
}

public class RemoveItemEndpoint(IMediator mediator, ICartCookieAccessor cartCookieAccessor)
    : Endpoint<RemoveItemRequest, EmptyResponse>
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartCookieAccessor _cartCookieAccessor = cartCookieAccessor;

    public override void Configure()
    {
        Delete(EndpointPath.CartItem);
        Options(s =>
        {
            s.WithName("RemoveShoppingCartItem")
                .WithSummary("Remove an item from the shopping cart");
        });
        PreProcessor<CartPreProcessor<RemoveItemRequest>>();
        AllowAnonymous();
    }

    public override async Task HandleAsync(RemoveItemRequest req, CancellationToken ct)
    {
        var cartId = _cartCookieAccessor.CartId;
        var command = new RemoveItemCommand(cartId, req.ItemId);

        await _mediator.Send(command, ct);

        await Send.OkAsync(cancellation: ct);
    }
}
