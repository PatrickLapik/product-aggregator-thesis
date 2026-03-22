using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Accessors;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Application.Features.Checkout.Queries.GetSummary;

namespace ProductAggregator.Api.Endpoints.Checkout.GetSummary;

[DisplayName("CheckoutSummary")]
public class GetSummaryResponse
{
    public List<VendorSummaryDto> VendorSummaries { get; init; } = null!;
    public List<CartItemDto> CartItems { get; init; } = null!;
}

public class GetSummaryEndpoint(IMediator mediator, ICartCookieAccessor cartCookieAccessor)
    : Endpoint<EmptyRequest, GetSummaryResponse>
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartCookieAccessor _cartCookieAccessor = cartCookieAccessor;

    public override void Configure()
    {
        Get(EndpointPath.Checkout);
        Options(s =>
        {
            s.WithName("GetCheckoutSummary")
                .WithSummary("Get checkout summary for a shopping cart");
        });
        AllowAnonymous();
    }

    public override async Task HandleAsync(EmptyRequest request, CancellationToken ct)
    {
        var cartId = _cartCookieAccessor.CartId;

        var product = await _mediator.Send(new GetSummaryRequest(cartId), ct);

        await Send.OkAsync(
            new GetSummaryResponse
            {
                VendorSummaries = product.VendorSummaries,
                CartItems = product.CartItems,
            },
            ct
        );
    }
}
