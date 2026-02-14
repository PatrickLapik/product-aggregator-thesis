using System.Data;
using Dapper;
using MediatR;
using ProductAggregator.Application.Features.Common;

namespace ProductAggregator.Application.Features.Products.Queries.GetAll;

public record ProductsGetAllRequest(int? Page, int? Limit, string? Category)
    : IRequest<PaginatedResult<ProductDto>>;

public record ProductDto(
    string Url,
    string Name,
    string? ImageUrl,
    decimal BestPrice,
    decimal BestPriceBaseAmount,
    string BestPriceVendor,
    List<string> OtherVendors,
    string Volume,
    string UnitPrice
);

public class ProductsGetAllHandler(IDbConnection db)
    : IRequestHandler<ProductsGetAllRequest, PaginatedResult<ProductDto>>
{
    private readonly IDbConnection _db = db;

    public async Task<PaginatedResult<ProductDto>> Handle(
        ProductsGetAllRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.Limit > 100)
            request = request with { Limit = 100 };

        var sql = """
            SELECT COUNT(DISTINCT p."Id") AS "TotalItems",
                CEIL(COUNT(DISTINCT p."Id")::decimal / @Limit) AS "TotalPages"
            FROM "Products" p;

            WITH paginated_products AS (
                SELECT DISTINCT p."Id"
                FROM "Products" p
                ORDER BY p."Id"
                LIMIT @Limit
                OFFSET (@Page - 1) * @Limit
            )
            SELECT 
                vp."ProductId",
                vp."Url",
                vp."Title" AS "Name",
                m."Key" AS "ImageKey",
                pr."BaseAmount" AS "PriceBaseAmount",
                pr."DiscountMultiplier",
                pr."UnitPrice",
                ua."Amount" AS "VolumeAmount",
                mu."Unit" AS "VolumeUnit",
                mu."BaseUnit" AS "VolumeBaseUnit",
                mu."ConversionFactor" AS "VolumeConversionFactor",
                v."Name" AS "VendorName"
            FROM paginated_products pp
            INNER JOIN "VendorProducts" vp ON vp."ProductId" = pp."Id"
            LEFT JOIN "Products" p ON vp."ProductId" = p."Id"
            LEFT JOIN "ProductMedia" pm ON p."Id" = pm."ProductId"
            LEFT JOIN "Media" m ON pm."MediaId" = m."Id"
            LEFT JOIN "Prices" pr ON vp."ProductId" = pr."ProductId"
                AND vp."VendorId" = pr."VendorId"
            LEFT JOIN "UnitAmounts" ua ON p."Id" = ua."ProductId"
            LEFT JOIN "MeasurementUnits" mu ON ua."MeasurementUnitId" = mu."Id"
            LEFT JOIN "Vendors" v ON vp."VendorId" = v."Id"
            ORDER BY vp."ProductId";
            """;

        using var multi = await _db.QueryMultipleAsync(sql, new { request.Page, request.Limit });

        var pagedMeta = await multi.ReadFirstAsync<PaginatedResult>();
        var productRows = (await multi.ReadAsync<ProductRow>()).ToList();

        return new PaginatedResult<ProductDto>
        {
            Items = productRows
                .GroupBy(pr => pr.ProductId)
                .Select(g =>
                {
                    var bestPriceRow = g.OrderBy(pr =>
                            (pr.PriceBaseAmount ?? decimal.MaxValue) * (pr.DiscountMultiplier ?? 1)
                        )
                        .First();

                    var discount = bestPriceRow.DiscountMultiplier ?? 1;
                    var discountedPrice = Math.Round(
                        (bestPriceRow.PriceBaseAmount ?? 0) * discount,
                        2
                    );
                    var discountedUnitPrice = Math.Round(
                        (bestPriceRow.UnitPrice ?? 0) * discount,
                        2
                    );

                    var volume =
                        bestPriceRow.VolumeAmount.HasValue && bestPriceRow.VolumeUnit != null
                            ? $"{bestPriceRow.VolumeAmount} {bestPriceRow.VolumeUnit}"
                            : "";

                    var unitPriceDisplay = bestPriceRow.UnitPrice.HasValue
                        ? $"{discountedUnitPrice:0.00} €/{bestPriceRow.VolumeBaseUnit}"
                        : "0.00";

                    return new ProductDto(
                        Url: bestPriceRow.Url,
                        Name: bestPriceRow.Name,
                        ImageUrl: bestPriceRow.ImageKey != null
                            ? $"https://pub-cdc5bc0d61034bfd85d90c70d6512353.r2.dev/{bestPriceRow.ImageKey}"
                            : null,
                        BestPrice: discountedPrice,
                        BestPriceBaseAmount: Math.Round(bestPriceRow.PriceBaseAmount ?? 0, 2),
                        BestPriceVendor: bestPriceRow.VendorName ?? "Unknown",
                        OtherVendors:
                        [
                            .. g.Where(r => r.VendorName != bestPriceRow.VendorName)
                                .Select(r => r.VendorName ?? "Unknown")
                                .Where(n => n != "Unknown")
                                .Distinct(),
                        ],
                        Volume: volume,
                        UnitPrice: unitPriceDisplay
                    );
                })
                .ToList(),
            TotalPages = pagedMeta.TotalPages,
            TotalItems = pagedMeta.TotalItems,
            Page = request.Page ?? 1,
            Limit = request.Limit ?? 20,
        };
    }
}

public class ProductRow
{
    public Guid ProductId { get; set; }
    public string Url { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ImageKey { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? PriceBaseAmount { get; set; }
    public decimal? DiscountMultiplier { get; set; }
    public decimal? VolumeAmount { get; set; }
    public string? VolumeUnit { get; set; }
    public string? VolumeBaseUnit { get; set; }
    public decimal? VolumeConversionFactor { get; set; }
    public string? VendorName { get; set; }
}
