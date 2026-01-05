using MediatR;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Application.IntegrationEvents.VendorProduct;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IUnitOfWork uow,
    IVendorProductRepository vendorProductRepository,
    IPriceRepository priceRepository
) : IRequestHandler<CreateVendorProductCommand>
{
    public async Task Handle(CreateVendorProductCommand command, CancellationToken cancellationToken)
    {
        var existingVendorProduct = await vendorProductRepository
            .GetBySkuAsync(command.VendorProduct.Sku, cancellationToken);
        
        if (existingVendorProduct is null)
        {
            uow.AddIntegrationEvent(
                new VendorProductMatchNotFoundViaSkuIntegrationEvent(VendorId.From(command.VendorId), command.VendorProduct)
            );

            await uow.SaveChangesAsync(cancellationToken);

            return;
        }

        var currentPrice = await priceRepository
            .GetCurrentPriceAsync(existingVendorProduct.VendorId, existingVendorProduct.ProductId, cancellationToken);

        var newPrice = command.VendorProduct.Price
            .ToPriceAggregate(currentPrice.VendorId, currentPrice.ProductId);

        if (!currentPrice.IsSameAs(newPrice))
        {
            currentPrice.Expire();

            await priceRepository.CreateAsync(newPrice, cancellationToken);
        }

        await uow.SaveChangesAsync(cancellationToken);

        return;
    }
}