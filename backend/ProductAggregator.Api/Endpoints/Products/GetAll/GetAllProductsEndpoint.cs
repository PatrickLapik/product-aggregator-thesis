using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Endpoints.Common.Dto;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Application.Common.Enums;
using ProductAggregator.Application.Features.Common;
using ProductAggregator.Application.Features.Products.Queries.GetAll;
using Quartz.Util;

namespace ProductAggregator.Api.Endpoints.Products.GetAll;

public class GetAllProductsRequest
{
    [DefaultValue(1)]
    public int? Page { get; init; } = 1;

    [DefaultValue(20)]
    public int? Limit { get; init; } = 20;
    public string? Category { get; init; }
    public SortOrder? Order { get; init; }
    public ProductSortableFields? Field { get; init; }
    public string? Search { get; init; }
}

[DisplayName("ProductListItem")]
public class GetAllProductsResponse
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = null!;
    public string Url { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public decimal PriceFinalAmount { get; init; }
    public decimal PriceBaseAmount { get; init; }
    public decimal UnitPriceBaseAmount { get; init; }
    public decimal UnitPriceFinalAmount { get; init; }
    public string UnitPriceUnit { get; init; } = null!;
    public string Vendor { get; init; } = null!;
    public List<string> OtherVendors { get; init; } = [];
    public string Volume { get; init; } = null!;
}

public class GetAllProductsEndpoint(IMediator mediator)
    : Endpoint<GetAllProductsRequest, PaginationResponse<GetAllProductsResponse>>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Get(EndpointPath.Products);
        Options(s =>
        {
            s.WithName("GetAllProducts").WithSummary("Get all products");
        });
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAllProductsRequest req, CancellationToken ct)
    {
        var products = await _mediator.Send(
            new Application.Features.Products.Queries.GetAll.GetAllProductsRequest(
                Page: req.Page,
                Limit: req.Limit,
                Category: req.Category,
                Search: req.Search?.TrimEmptyToNull(),
                Sort: req.Field,
                Order: req.Order
            ),
            ct
        );

        await Send.OkAsync(products.ToResponse(), cancellation: ct);
    }
}

public static class GetAllProductsResponseMapper
{
    public static PaginationResponse<GetAllProductsResponse> ToResponse(
        this PaginatedResult<ProductDto>? dto
    )
    {
        return new PaginationResponse<GetAllProductsResponse>
        {
            Page = dto?.Page ?? 1,
            TotalPages = dto?.TotalPages <= 1 ? 1 : dto?.TotalPages ?? 1,
            TotalItems = dto?.TotalItems ?? 0,
            Items =
                dto?.Items?.Select(p =>
                    {
                        return new GetAllProductsResponse
                        {
                            ProductId = p.ProductId,
                            Url = p.Url,
                            Name = p.Name,
                            ImageUrl = p.ImageUrl,
                            PriceBaseAmount = p.PriceBaseAmount,
                            PriceFinalAmount = p.PriceFinalAmount,
                            UnitPriceBaseAmount = p.UnitPriceBaseAmount,
                            UnitPriceFinalAmount = p.UnitPriceFinalAmount,
                            UnitPriceUnit = p.UnitPriceUnit,
                            Vendor = p.Vendor,
                            OtherVendors = p.OtherVendors,
                            Volume = p.Volume,
                        };
                    })
                    .ToList()
                ?? [],
        };
    }
}
