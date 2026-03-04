using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Accessors;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Api.PreProcessors;
using ProductAggregator.Application.Features.ShoppingCart.Queries.Get;

namespace ProductAggregator.Api.Endpoints.ShoppingCart.Get;

[DisplayName("ShoppingCart")]
public class GetShoppingCartEndpointResponse
{
    public Guid Id { get; init; }
    public List<ShoppingCartItem> Items { get; init; } = [];
}

[DisplayName("ShoppingCartItem")]
public class ShoppingCartItem
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public decimal Quantity { get; init; }
    public string? ImageUrl { get; init; }
    public string Name { get; init; } = null!;
}

public class GetShoppingCartEndpoint(IMediator mediator, ICartCookieAccessor cartCookieAccessor)
    : Endpoint<EmptyRequest, GetShoppingCartEndpointResponse?>
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartCookieAccessor _cartCookieAccessor = cartCookieAccessor;

    public override void Configure()
    {
        Get(EndpointPath.Cart);
        Options(s =>
        {
            s.WithName("GetShoppingCart").WithSummary("Get the current shopping cart");
        });
        PreProcessor<CartPreProcessor<EmptyRequest>>();
        AllowAnonymous();
    }

    public override async Task HandleAsync(EmptyRequest req, CancellationToken ct)
    {
        var cartId = _cartCookieAccessor.CartId;
        var result = await _mediator.Send(new GetCartQuery(cartId), ct);

        await Send.OkAsync(result.ToResponse(), cancellation: ct);
    }
}

public static class GetShoppingCartEndpointExtensions
{
    public static GetShoppingCartEndpointResponse? ToResponse(this ShoppingCartDto? cartDto)
    {
        if (cartDto == null)
            return null;
        return new GetShoppingCartEndpointResponse
        {
            Id = cartDto.Id,
            Items = cartDto
                .Items.Select(i => new ShoppingCartItem
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    ImageUrl = i.ImageUrl,
                    Name = i.Name,
                })
                .ToList(),
        };
    }
}
