using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Options;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ShoppingCartAggregate = ProductAggregator.Domain.Entities.ShoppingCartAggregate.ShoppingCart;

namespace ProductAggregator.Application.Features.ShoppingCart.Commands.AddItem;

public record AddItemCommand(Guid ProductId, Guid ShoppingCartId, decimal Quantity) : IRequest;

public class AddItemCommandHandler(
    IUnitOfWork uow,
    IShoppingCartRepository shoppingCartRepository,
    IProductRepository productRepository,
    IMeasurementUnitRepository measurementUnitRepository,
    IOptions<GeneralOptions> generalOptions
) : IRequestHandler<AddItemCommand>
{
    private readonly IUnitOfWork uow = uow;
    private readonly IShoppingCartRepository shoppingCartRepository = shoppingCartRepository;
    private readonly IProductRepository productRepository = productRepository;
    private readonly IMeasurementUnitRepository measurementUnitRepository =
        measurementUnitRepository;
    private readonly IOptions<GeneralOptions> _generalOptions = generalOptions;

    public async Task Handle(AddItemCommand request, CancellationToken cancellationToken)
    {
        var shoppingCartId = ShoppingCartId.From(request.ShoppingCartId);

        var shoppingCart = await shoppingCartRepository.GetByIdAsync(
            shoppingCartId,
            cancellationToken
        );

        if (shoppingCart is null)
        {
            shoppingCart = new ShoppingCartAggregate(id: shoppingCartId);

            await shoppingCartRepository.CreateAsync(shoppingCart, cancellationToken);
        }

        var product =
            await productRepository.GetById(ProductId.From(request.ProductId), cancellationToken)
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

        if (shoppingCart.Items.Count >= _generalOptions.Value.MaxItemsPerCart)
            throw new BusinessRuleException(
                $"Cannot add more than {_generalOptions.Value.MaxItemsPerCart} items to the cart"
            );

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
