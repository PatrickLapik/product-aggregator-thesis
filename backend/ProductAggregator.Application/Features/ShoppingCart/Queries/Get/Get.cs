using System.Data;
using Dapper;
using MediatR;
using ProductAggregator.Application.Exceptions;

namespace ProductAggregator.Application.Features.ShoppingCart.Queries.Get;

public record GetCartQuery(Guid ShoppingCartId) : IRequest<ShoppingCartDto>;

public record ShoppingCartDto(Guid Id, List<ShoppingCartItemDto> Items);

public record ShoppingCartItemDto(Guid Id, Guid ProductId, decimal Quantity);

public class GetShoppingCartHandler(IDbConnection db)
    : IRequestHandler<GetCartQuery, ShoppingCartDto>
{
    private readonly IDbConnection db = db;

    public async Task<ShoppingCartDto> Handle(
        GetCartQuery request,
        CancellationToken cancellationToken
    )
    {
        var cartId = ShoppingCartId.From(request.ShoppingCartId);

        var sql = """
                SELECT
                    sc."Id" AS "ShoppingCartId",

                    sci."Id" AS "ItemId",
                    sci."ProductId",
                    sci."Quantity"
                FROM "ShoppingCarts" sc
                LEFT JOIN "ShoppingCartItems" sci ON sc."Id" = sci."ShoppingCartId"
                WHERE sc."Id" = @Id
            """;

        var shoppingCartRows = await db.QueryAsync<
            ShoppingCartRow,
            ShoppingCartItemRow,
            ShoppingCartRow
        >(
            sql,
            (cart, item) =>
            {
                cart.Items.Add(item);
                return cart;
            },
            new { Id = request.ShoppingCartId },
            splitOn: "ItemId"
        );

        var shoppingCart =
            shoppingCartRows.FirstOrDefault()
            ?? throw new NotFoundException("Shopping cart not found");

        return new ShoppingCartDto(
            Id: shoppingCart.ShoppingCartId,
            Items: shoppingCart
                .Items.Where(i => i != null)
                .Select(i => new ShoppingCartItemDto(i!.ItemId, i.ProductId, i.Quantity))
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
}
