using MediatR;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Application.Features.ShoppingCart.Commands.AddItem;

public record AddItemCommand(Guid ProductId, Guid ShoppingCartId, decimal Quantity) : IRequest;

public class AddItemCommandHandler(
    IUnitOfWork uow,
    IShoppingCartRepository shoppingCartRepository,
    IProductRepository productRepository
) : IRequestHandler<AddItemCommand>
{
    private readonly IUnitOfWork uow = uow;
    private readonly IShoppingCartRepository shoppingCartRepository = shoppingCartRepository;
    private readonly IProductRepository productRepository = productRepository;

    public async Task Handle(AddItemCommand request, CancellationToken cancellationToken)
    {
        var shoppingCartId = ShoppingCartId.From(request.ShoppingCartId);

        var shoppingCart =
            await shoppingCartRepository.GetByIdAsync(shoppingCartId, cancellationToken)
            ?? throw new NotFoundException("Shopping cart not found");

        var product =
            await productRepository.GetById(ProductId.From(request.ProductId), cancellationToken)
            ?? throw new NotFoundException("Product not found");

        var shoppingCartItem = new ShoppingCartItem(
            id: ShoppingCartItemId.From(Guid.NewGuid()),
            shoppingCartId: shoppingCart.Id,
            productId: product.Id,
            quantity: Quantity.From(request.Quantity)
        );

        shoppingCart.AddItem(shoppingCartItem);

        await uow.SaveChangesAsync(cancellationToken);
    }
}
