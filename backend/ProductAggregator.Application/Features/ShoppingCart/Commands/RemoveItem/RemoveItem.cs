using MediatR;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Application.Features.ShoppingCart.Commands.RemoveItem;

public record RemoveItemCommand(Guid ShoppingCartId, Guid ItemId) : IRequest;

public class RemoveItemCommandHandler(
    IUnitOfWork uow,
    IShoppingCartRepository shoppingCartRepository,
    IShoppingCartItemRepository shoppingCartItemRepository
) : IRequestHandler<RemoveItemCommand>
{
    private readonly IUnitOfWork uow = uow;
    private readonly IShoppingCartRepository shoppingCartRepository = shoppingCartRepository;
    private readonly IShoppingCartItemRepository shoppingCartItemRepository =
        shoppingCartItemRepository;

    public async Task Handle(RemoveItemCommand request, CancellationToken cancellationToken)
    {
        var shoppingCartId = ShoppingCartId.From(request.ShoppingCartId);

        var shoppingCart =
            await shoppingCartRepository.GetByIdAsync(shoppingCartId, cancellationToken)
            ?? throw new NotFoundException("Shopping cart not found");

        var shoppingCartItem =
            await shoppingCartItemRepository.GetByIdAsync(
                ShoppingCartItemId.From(request.ItemId),
                cancellationToken
            ) ?? throw new NotFoundException("Shopping cart item not found");

        shoppingCart.RemoveItem(shoppingCartItem.Id);

        await uow.SaveChangesAsync(cancellationToken);
    }
}
