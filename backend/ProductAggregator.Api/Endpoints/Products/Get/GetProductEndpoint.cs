using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Application.Features.Products.Queries.Get;

namespace ProductAggregator.Api.Endpoints.Products.Get;

public class GetProductEndpointRequest
{
    public Guid Id { get; init; }
}

[DisplayName("Product")]
public class GetProductResponse
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public string? ImageUrl { get; init; }
    public string? Ean { get; init; }
    public string VolumeUnit { get; init; } = null!;
    public List<GetProductVendor> VendorData { get; init; } = null!;
}

[DisplayName("VendorProduct")]
public class GetProductVendor
{
    public string Vendor { get; init; } = null!;
    public string Url { get; init; } = null!;
    public decimal PriceBaseAmount { get; init; }
    public decimal PriceFinalAmount { get; init; }
    public decimal UnitPriceBaseAmount { get; init; }
    public decimal UnitPriceFinalAmount { get; init; }
    public DateTime LastUpdated { get; init; }
}

public class GetProductEndpoint(IMediator mediator)
    : Endpoint<GetProductEndpointRequest, GetProductResponse>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Get(EndpointPath.Product);
        Options(s =>
        {
            s.WithName("GetProduct").WithSummary("Get a product by id");
        });
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetProductEndpointRequest request, CancellationToken ct)
    {
        var product = await _mediator.Send(new GetProductRequest(request.Id), ct);

        if (product is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(product.ToResponse(), ct);
    }
}

public static class ProductsResponseMapper
{
    public static GetProductResponse ToResponse(this ProductDto dto)
    {
        return new GetProductResponse
        {
            ProductId = dto.ProductId,
            Name = dto.Name,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            Ean = dto.Ean,
            VolumeUnit = dto.VolumeUnit,
            VendorData = dto
                .VendorProducts.Select(vp => new GetProductVendor
                {
                    Vendor = vp.Vendor,
                    Url = vp.Url,
                    PriceBaseAmount = vp.PriceBaseAmount,
                    PriceFinalAmount = vp.PriceFinalAmount,
                    UnitPriceBaseAmount = vp.UnitPriceBaseAmount,
                    UnitPriceFinalAmount = vp.UnitPriceFinalAmount,
                    LastUpdated = vp.LastUpdated,
                })
                .ToList(),
        };
    }
}
