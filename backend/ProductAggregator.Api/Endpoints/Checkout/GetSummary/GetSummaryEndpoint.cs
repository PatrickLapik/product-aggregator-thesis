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

[DisplayName("VendorSummary")]
public class VendorSummaryDto
{
    public Guid VendorId { get; init; }
    public string VendorName { get; init; } = null!;
    public int VendorRank { get; init; }
    public int CoveredItems { get; init; }
    public int TotalItems { get; init; }
    public int ExactCount { get; init; }
    public int SubstituteCount { get; init; }
    public decimal TotalCost { get; init; }
}

[DisplayName("CheckoutSummaryCartItem")]
public class CartItemDto
{
    public Guid CartItemId { get; init; }
    public decimal Quantity { get; init; }
    public string Name { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public List<CartItemVendorDto> Vendors { get; init; } = null!;
}

[DisplayName("CheckoutSummaryCartItemVendor")]
public class CartItemVendorDto
{
    public Guid VendorId { get; init; }
    public string VendorName { get; init; } = null!;
    public int VendorRank { get; init; }
    public CartItemMatchType MatchType { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public string ProductUrl { get; init; } = null!;
    public string BaseUnit { get; init; } = null!;
    public decimal? PriceBaseAmount { get; init; }
    public decimal? PriceFinalAmount { get; init; }
    public decimal? UnitPriceBaseAmount { get; init; }
    public decimal? UnitPriceFinalAmount { get; init; }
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
                VendorSummaries = product
                    .VendorSummaries.Select(v => new VendorSummaryDto
                    {
                        VendorId = v.VendorId,
                        VendorName = v.VendorName,
                        VendorRank = v.VendorRank,
                        CoveredItems = v.CoveredItems,
                        TotalItems = v.TotalItems,
                        ExactCount = v.ExactCount,
                        SubstituteCount = v.SubstituteCount,
                        TotalCost = v.TotalCost,
                    })
                    .ToList(),
                CartItems = product
                    .CartItems.Select(c => new CartItemDto
                    {
                        CartItemId = c.CartItemId,
                        Quantity = c.Quantity,
                        Name = c.Name,
                        ImageUrl = c.ImageUrl,
                        Vendors = c
                            .Vendors.Select(v => new CartItemVendorDto
                            {
                                BaseUnit = v.BaseUnit,
                                VendorId = v.VendorId,
                                ProductName = v.ProductName,
                                VendorName = v.VendorName,
                                VendorRank = v.VendorRank,
                                MatchType = v.MatchType,
                                ProductId = v.ProductId,
                                ProductUrl = v.ProductUrl,
                                ImageUrl = v.ImageUrl,
                                PriceBaseAmount = v.PriceBaseAmount,
                                PriceFinalAmount = v.PriceFinalAmount,
                                UnitPriceBaseAmount = v.UnitPriceBaseAmount,
                                UnitPriceFinalAmount = v.UnitPriceFinalAmount,
                            })
                            .ToList(),
                    })
                    .ToList(),
            },
            ct
        );
    }
}
