using MediatR;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

// NOT USED FOR NOW
public class CreateVendorProductHandler(
    IUnitOfWork uow,
    IVendorProductRepository vendorProductRepository,
    IVendorRepository vendorRepository,
    IPriceRepository priceRepository
) : IRequestHandler<CreateVendorProductCommand>
{
    public async Task Handle(
        CreateVendorProductCommand command,
        CancellationToken cancellationToken
    )
    {
        var vendorExists =
            await vendorRepository.GetById(VendorId.From(command.VendorId), cancellationToken)
            ?? throw new BusinessRuleException($"Vendor {command.VendorId}, does not exists");

        var existingVendorProduct = await vendorProductRepository.GetBySkuAsync(
            Text.From(command.VendorProduct.Sku),
            cancellationToken
        );

        if (existingVendorProduct is null)
        {
            uow.AddApplicationEvent(
                new VendorProductMatchNotFoundViaSkuEvent(vendorExists.Id, command.VendorProduct)
            );

            await uow.SaveChangesAsync(cancellationToken);

            return;
        }

        var currentPrice = await priceRepository.GetCurrentPriceAsync(
            existingVendorProduct.VendorId,
            existingVendorProduct.ProductId,
            cancellationToken
        );

        var newPrice = command.VendorProduct.Price.ToPriceAggregate(
            currentPrice.VendorId,
            currentPrice.ProductId
        );

        if (!currentPrice.IsSameAs(newPrice))
        {
            currentPrice.Expire();

            await priceRepository.CreateAsync(newPrice, cancellationToken);
        }

        await uow.SaveChangesAsync(cancellationToken);

        return;
    }
}
