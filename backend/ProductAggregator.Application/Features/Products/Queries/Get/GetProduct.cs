using System.Data;
using Dapper;
using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Options;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.Products.Queries.Get;

public record GetProductRequest(Guid Id) : IRequest<ProductDto>;

public record VendorProductDto(
    string Vendor,
    string Url,
    decimal PriceBaseAmount,
    decimal PriceFinalAmount,
    decimal UnitPriceBaseAmount,
    decimal UnitPriceFinalAmount,
    DateTime LastUpdated
);

public record ProductDto(
    Guid ProductId,
    string Ean,
    string? ImageUrl,
    string Name,
    string? Description,
    string VolumeUnit,
    List<VendorProductDto> VendorProducts
);

public class GetProductHandler(IDbConnection db, IOptions<R2Options> options)
    : IRequestHandler<GetProductRequest, ProductDto>
{
    private readonly IDbConnection _db = db;
    private readonly string _objectAccessBaseUrl = options.Value.ObjectAccessBaseUrl;

    public async Task<ProductDto> Handle(
        GetProductRequest request,
        CancellationToken cancellationToken
    )
    {
        var id = ProductId.From(request.Id);

        var sql = """
            SELECT
                p."Id" AS "ProductId",
                p."Ean",
                m."Key" AS "ImageKey",
                mu."BaseUnit" AS "VolumeUnit",

                v."Name" AS "Vendor",
                vp."Title" AS "Name",
                vp."Url",
                vp."Description",
                pr."BaseAmount" AS "PriceBaseAmount",
                ROUND(pr."BaseAmount" * pr."DiscountMultiplier", 2) AS "PriceFinalAmount",
                pr."UnitPrice" AS "UnitPriceBaseAmount",
                ROUND(pr."UnitPrice" * pr."DiscountMultiplier", 2) AS "UnitPriceFinalAmount",
                pr."CreatedAt" AS "LastUpdated"
            FROM "Products" p
            LEFT JOIN "VendorProducts" vp ON p."Id" = vp."ProductId"
            LEFT JOIN "Vendors" v ON vp."VendorId" = v."Id"
            LEFT JOIN "ProductMedia" pm ON p."Id" = pm."ProductId"
            LEFT JOIN "Media" m ON pm."MediaId" = m."Id"
            LEFT JOIN "Prices" pr ON pr."ProductId" = vp."ProductId" AND pr."VendorId" = vp."VendorId"
            LEFT JOIN "UnitAmounts" ua ON ua."ProductId" = vp."ProductId"
            LEFT JOIN "MeasurementUnits" mu ON ua."MeasurementUnitId" = mu."Id"
                WHERE p."Id" = @Id AND pr."ValidTo" IS NULL
            ORDER BY p."Id";
            """;

        var productRow = new ProductRow { };

        await _db.QueryAsync<ProductRow, VendorProductRow, ProductRow>(
            sql,
            (product, vendorProduct) =>
            {
                if (productRow.VendorData.Count == 0)
                {
                    productRow = product;
                }

                productRow.VendorData.Add(vendorProduct);
                return productRow;
            },
            splitOn: "Vendor",
            param: new { Id = id.Value }
        );

        return new ProductDto(
            ProductId: productRow.ProductId,
            Ean: productRow.Ean,
            ImageUrl: string.IsNullOrEmpty(productRow.ImageKey)
                ? null
                : new UriBuilder(_objectAccessBaseUrl)
                {
                    Path = productRow.ImageKey,
                }.Uri.ToString(),
            Name: productRow.VendorData.Where(vp => vp.Name != null)?.FirstOrDefault()?.Name
                ?? string.Empty,
            Description: productRow
                .VendorData.Where(vp => vp.Description != null)
                ?.FirstOrDefault()
                ?.Description
                ?? null,
            VolumeUnit: productRow.VolumeUnit,
            VendorProducts: productRow
                .VendorData.OrderBy(vp => vp.PriceFinalAmount)
                .Select(vp => new VendorProductDto(
                    Vendor: vp.Vendor,
                    Url: vp.Url,
                    PriceBaseAmount: vp.PriceBaseAmount,
                    PriceFinalAmount: vp.PriceFinalAmount,
                    UnitPriceBaseAmount: vp.UnitPriceBaseAmount,
                    UnitPriceFinalAmount: vp.UnitPriceFinalAmount,
                    LastUpdated: vp.LastUpdated
                ))
                .ToList()
        );
    }
}

public class ProductRow
{
    public Guid ProductId { get; set; }
    public string Ean { get; set; } = null!;
    public string ImageKey { get; set; } = null!;
    public string VolumeUnit { get; set; } = null!;
    public ICollection<VendorProductRow> VendorData { get; set; } = [];
}

public class VendorProductRow
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Vendor { get; set; } = null!;
    public string Url { get; set; } = null!;
    public decimal PriceBaseAmount { get; set; }
    public decimal PriceFinalAmount { get; set; }
    public decimal UnitPriceBaseAmount { get; set; }
    public decimal UnitPriceFinalAmount { get; set; }
    public DateTime LastUpdated { get; set; }
}
