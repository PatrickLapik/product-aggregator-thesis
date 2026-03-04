using MediatR;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Application.Features.ShoppingCartItems.Commands.Update;

public record UpdateCommand(Guid ShoppingCartItemId, decimal Quantity) : IRequest;

public class UpdateCommandHandler(
    IUnitOfWork uow,
    IShoppingCartItemRepository shoppingCartItemRepository,
    IProductRepository productRepository,
    IMeasurementUnitRepository measurementUnitRepository
) : IRequestHandler<UpdateCommand>
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IShoppingCartItemRepository _shoppingCartItemRepository =
        shoppingCartItemRepository;
    private readonly IProductRepository productRepository = productRepository;
    private readonly IMeasurementUnitRepository measurementUnitRepository =
        measurementUnitRepository;

    public async Task Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var itemId = ShoppingCartItemId.From(request.ShoppingCartItemId);

        var item =
            await _shoppingCartItemRepository.GetByIdAsync(itemId, cancellationToken)
            ?? throw new NotFoundException("Shopping cart item not found");

        var product =
            await productRepository.GetById(item.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product not found");

        if (request.Quantity % 1 != 0 && product.UnitAmount?.Amount?.Value is not null)
            throw new BusinessRuleException("Product does not support fractional quantities");

        if (request.Quantity % 1 == 0 && product.UnitAmount?.Amount?.Value is null)
        {
            var measurementUnit =
                await measurementUnitRepository.GetByIdAsync(
                    product.UnitAmount?.MeasurementUnitId ?? throw new InvalidOperationException(),
                    cancellationToken
                ) ?? throw new NotFoundException("Measurement unit not found");

            if (!measurementUnit.DoesSupportFractionalQuantities())
                throw new BusinessRuleException("Product does not support whole quantities");
        }

        var newQuantity = Quantity.From(request.Quantity);

        item.UpdateQuantity(newQuantity);

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
