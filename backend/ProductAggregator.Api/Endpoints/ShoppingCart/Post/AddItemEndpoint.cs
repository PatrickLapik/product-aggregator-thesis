using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Accessors;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Api.PreProcessors;
using ProductAggregator.Application.Features.ShoppingCart.Commands.AddItem;

namespace ProductAggregator.Api.Endpoints.ShoppingCart.Post;

[DisplayName("AddShoppingCartItemRequest")]
public class AddItemRequest
{
    public Guid ProductId { get; init; }
    public decimal Quantity { get; init; }
}

public class AddItemEndpoint(IMediator mediator, ICartCookieAccessor cartCookieAccessor)
    : Endpoint<AddItemRequest, EmptyResponse>
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartCookieAccessor _cartCookieAccessor = cartCookieAccessor;

    public override void Configure()
    {
        Post(EndpointPath.Cart);
        Options(s =>
        {
            s.WithName("AddShoppingCartItem").WithSummary("Add an item to the shopping cart");
        });
        PreProcessor<CartPreProcessor<AddItemRequest>>();
        AllowAnonymous();
    }

    public override async Task HandleAsync(AddItemRequest req, CancellationToken ct)
    {
        var cartId = _cartCookieAccessor.CartId;

        await _mediator.Send(new AddItemCommand(req.ProductId, cartId, req.Quantity), ct);

        await Send.OkAsync(cancellation: ct);
    }
}
