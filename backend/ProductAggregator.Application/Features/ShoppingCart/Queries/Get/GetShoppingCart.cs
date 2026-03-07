using System.Data;
using Dapper;
using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Options;

namespace ProductAggregator.Application.Features.ShoppingCart.Queries.Get;

public record GetCartQuery(Guid ShoppingCartId) : IRequest<ShoppingCartDto>;

public record ShoppingCartDto(Guid Id, List<ShoppingCartItemDto> Items);

public record ShoppingCartItemDto(
    Guid Id,
    Guid ProductId,
    decimal Quantity,
    string? ImageUrl,
    string Name
);

public class GetShoppingCartHandler(IDbConnection db, IOptions<R2Options> options)
    : IRequestHandler<GetCartQuery, ShoppingCartDto>
{
    private readonly IDbConnection db = db;
    private readonly string _objectAccessBaseUrl = options.Value.ObjectAccessBaseUrl;

    public async Task<ShoppingCartDto> Handle(
        GetCartQuery request,
        CancellationToken cancellationToken
    )
    {
        var cartId = ShoppingCartId.From(request.ShoppingCartId);

        var sql = """
            WITH cheapest_vp AS (
                SELECT DISTINCT ON (vp."ProductId")
                    vp."ProductId",
                    vp."Title",
                    (pr."BaseAmount" * pr."DiscountMultiplier") AS "PriceFinalAmount"
                FROM "VendorProducts" vp
                LEFT JOIN "Prices" pr ON vp."ProductId" = pr."ProductId" AND vp."VendorId" = pr."VendorId"
                    WHERE pr."ValidTo" IS NULL
                ORDER BY vp."ProductId", "PriceFinalAmount"
            )
            SELECT
                sc."Id" AS "ShoppingCartId",

                sci."Id" AS "ItemId",
                m."Key" AS "ImageKey",
                vp."Title" AS "Name",
                sci."ProductId",
                sci."Quantity"
            FROM "ShoppingCarts" sc
            LEFT JOIN "ShoppingCartItems" sci ON sc."Id" = sci."ShoppingCartId"
            LEFT JOIN cheapest_vp vp ON vp."ProductId" = sci."ProductId"
            LEFT JOIN "ProductMedia" pm ON pm."ProductId" = sci."ProductId"
            LEFT JOIN "Media" m ON pm."MediaId" = m."Id"
            WHERE sc."Id" = @Id
            ORDER BY sci."CreatedAt" DESC;
            """;

        ShoppingCartRow? shoppingCart = null;

        var shoppingCartRows = await db.QueryAsync<
            ShoppingCartRow,
            ShoppingCartItemRow,
            ShoppingCartRow
        >(
            sql,
            (cart, item) =>
            {
                shoppingCart ??= cart;

                if (
                    item != null
                    && !shoppingCart.Items.Any(i =>
                        i?.ItemId == item.ItemId || i?.ImageKey == item.ImageKey
                    )
                )
                {
                    shoppingCart.Items.Add(item);
                }

                return shoppingCart;
            },
            new { Id = request.ShoppingCartId },
            splitOn: "ItemId"
        );

        if (shoppingCart is null)
        {
            return new ShoppingCartDto(Id: cartId.Value, Items: []);
        }

        return new ShoppingCartDto(
            Id: shoppingCart.ShoppingCartId,
            Items: shoppingCart
                .Items.Where(i => i != null)
                .Select(i => new ShoppingCartItemDto(
                    Id: i!.ItemId,
                    ProductId: i.ProductId,
                    Quantity: i.Quantity,
                    Name: i.Name,
                    ImageUrl: string.IsNullOrEmpty(i.ImageKey)
                        ? null
                        : new UriBuilder(_objectAccessBaseUrl) { Path = i.ImageKey }.Uri.ToString()
                ))
                .ToList()
        );
    }
}

public class ShoppingCartRow
{
    public Guid ShoppingCartId { get; set; }
    public List<ShoppingCartItemRow?> Items { get; set; } = [];
}

public class ShoppingCartItemRow
{
    public Guid ItemId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public string ImageKey { get; set; } = null!;
    public string Name { get; set; } = null!;
}
