using MediatR;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Application.Features.ShoppingCart.Commands.RemoveItem;

public record RemoveItemCommand(Guid ShoppingCartId, Guid ItemId) : IRequest;

public class RemoveItemCommandHandler(
    IUnitOfWork uow,
    IShoppingCartRepository shoppingCartRepository
) : IRequestHandler<RemoveItemCommand>
{
    private readonly IUnitOfWork uow = uow;
    private readonly IShoppingCartRepository shoppingCartRepository = shoppingCartRepository;

    public async Task Handle(RemoveItemCommand request, CancellationToken cancellationToken)
    {
        var shoppingCartId = ShoppingCartId.From(request.ShoppingCartId);

        var shoppingCart =
            await shoppingCartRepository.GetByIdAsync(shoppingCartId, cancellationToken)
            ?? throw new NotFoundException("Shopping cart not found");

        var itemId = ShoppingCartItemId.From(request.ItemId);

        shoppingCart.RemoveItem(itemId);

        await uow.SaveChangesAsync(cancellationToken);
    }
}
