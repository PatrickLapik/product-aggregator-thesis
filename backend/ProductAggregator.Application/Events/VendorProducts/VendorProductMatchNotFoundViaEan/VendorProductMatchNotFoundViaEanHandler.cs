using MediatR;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Pgvector;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using DomainUnit = ProductAggregator.Domain.Entities.MeasurementUnitAggregate.Unit;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;

public class VendorProductMatchNotFoundViaEanHandler(
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    IContextProviderService<
        VendorProductContextRequest,
        VendorProductContextResponse
    > contextProviderService,
    IPrompt<VendorProductMatchRequest> promptBuilder,
    IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IVendorProductCreationService vendorProductCreationService,
    IMeasurementUnitRepository measurementUnitRepository
) : INotificationHandler<VendorProductMatchNotFoundViaEanEvent>
{
    public async Task Handle(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        await Validate(notification, cancellationToken);

        var generatedEmbedding = await embeddingGenerator.GenerateAsync(
            notification.Model.ToEmbeddingFormat(),
            cancellationToken: cancellationToken
        );

        var embedding = generatedEmbedding.ToPgVector();

        var possibleProductId = await FindPossibleMatch(notification, embedding, cancellationToken);

        var existingProduct = possibleProductId.HasValue
            ? await productRepository.GetById(possibleProductId.Value, cancellationToken)
            : null;

        await vendorProductCreationService.CreateVendorProductAsync(
            notification.VendorId,
            existingProduct?.Id,
            notification.Model,
            embedding,
            cancellationToken
        );
    }

    private async Task<ProductId?> FindPossibleMatch(
        VendorProductMatchNotFoundViaEanEvent notification,
        Vector embedding,
        CancellationToken cancellationToken
    )
    {
        var candidates = await contextProviderService.GetContextAsync(
            new VendorProductContextRequest(notification.VendorId, notification.Model, embedding),
            cancellationToken
        );

        var promptData = new VendorProductMatchRequest(notification.Model, candidates);

        var prompt = promptBuilder.BuildMessages(promptData);

        var chatOptions = new ChatOptions
        {
            MaxOutputTokens = 8000,
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.Medium },
        };

        var match = await chatClient.GetResponseAsync<VendorProductMatchResponse>(
            prompt,
            chatOptions,
            cancellationToken: cancellationToken
        );

        return match.Result.ProductId.HasValue
            ? ProductId.From(match.Result.ProductId.Value)
            : null;
    }

    private async Task Validate(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        var productId = ProductId.From(Guid.NewGuid());

        var unit = DomainUnit.From(notification.Model.Product.UnitAmount.MeasurementUnit);

        var measurementUnit =
            await measurementUnitRepository.GetByUnitAsync(unit, cancellationToken)
            ?? throw new BusinessRuleException($"No specified unit found {unit.Value}");

        notification.Model.Product.ToProductAggregate(productId, measurementUnit.Id);

        var existingVendorProduct = await vendorProductRepository.GetBySkuAsync(
            Text.From(notification.Model.Sku),
            cancellationToken
        );

        if (existingVendorProduct is not null)
            throw new InvalidOperationException(
                $"Vendor product with SKU {notification.Model.Sku} already exists for vendor {notification.VendorId}"
            );
    }
}
