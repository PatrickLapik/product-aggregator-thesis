using Microsoft.Extensions.AI;
using Pgvector;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.Events.Media.ProductMediaRequestedForUpload;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Services;

public class VendorProductAndProductCreationService(
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    IPriceRepository priceRepository,
    IMeasurementUnitRepository measurementUnitRepository,
    IProductMediaRepository productMediaRepository,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IUnitOfWork uow
) : IVendorProductCreationService
{
    public async Task CreateVendorProductAsync(
        VendorId vendorId,
        ProductId? productId,
        VendorProductModel model,
        CancellationToken cancellationToken = default
    )
    {
        var embeddingFormat = model.ToEmbeddingFormat();

        var embedding = await embeddingGenerator.GenerateAsync(
            embeddingFormat,
            cancellationToken: cancellationToken
        );

        await CreateVendorProductAsync(
            vendorId,
            productId,
            model,
            embedding.ToPgVector(),
            cancellationToken
        );
    }

    public async Task CreateVendorProductAsync(
        VendorId vendorId,
        ProductId? productId,
        VendorProductModel model,
        Vector embedding,
        CancellationToken cancellationToken = default
    )
    {
        if (productId is null)
        {
            productId = ProductId.From(Guid.NewGuid());

            var unit = Unit.From(model.Product.UnitAmount.MeasurementUnit);

            var measurementUnit =
                await measurementUnitRepository.GetByUnitAsync(unit, cancellationToken)
                ?? throw new BusinessRuleException($"No specified unit found {unit.Value}");

            var product = model.Product.ToProductAggregate(productId, measurementUnit.Id);

            await productRepository.CreateAsync(product, cancellationToken);
        }

        if (model.Product.Media is not null)
        {
            var media = await productRepository.GetMediaAsync(productId.Value, cancellationToken);

            // For now only upload one media per product. Later maybe have a way to determine if the picture is better
            if (media?.Count is not null || media?.Count is not 0)
            {
                var newMedia = model.Product.Media.ToMediaAggregate(productId.Value);

                await productMediaRepository.CreateAsync(
                    newMedia,
                    productId.Value,
                    cancellationToken
                );

                uow.AddApplicationEvent(
                    new ProductMediaRequestedForUploadEvent(
                        newMedia,
                        productId.Value,
                        model.Product.Media.Url
                    )
                );
            }
        }

        var vendorProduct = model.ToVendorProductAggregate(vendorId, productId.Value, embedding);

        var price = model.Price.ToPriceAggregate(vendorId, productId.Value);

        await vendorProductRepository.CreateAsync(vendorProduct, cancellationToken);

        await priceRepository.CreateAsync(price, cancellationToken);
    }
}
