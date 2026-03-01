using MediatR;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Application.Features.ShoppingCartItems.Commands.Update;

public record UpdateCommand(Guid ShoppingCartItemId, decimal Quantity) : IRequest;

public class UpdateCommandHandler(
    IUnitOfWork uow,
    IShoppingCartItemRepository shoppingCartItemRepository
) : IRequestHandler<UpdateCommand>
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IShoppingCartItemRepository _shoppingCartItemRepository =
        shoppingCartItemRepository;

    public async Task Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var itemId = ShoppingCartItemId.From(request.ShoppingCartItemId);

        var item =
            await _shoppingCartItemRepository.GetByIdAsync(itemId, cancellationToken)
            ?? throw new NotFoundException("Shopping cart item not found");

        var newQuantity = Quantity.From(request.Quantity);

        item.UpdateQuantity(newQuantity);

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
