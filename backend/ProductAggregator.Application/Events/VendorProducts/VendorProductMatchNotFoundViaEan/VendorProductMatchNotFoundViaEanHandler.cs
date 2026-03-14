using System.Text.Json;
using System.Text.Json.Schema;
using MediatR;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;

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
    IVendorProductCreationService vendorProductCreationService
) : INotificationHandler<VendorProductMatchNotFoundViaEanEvent>
{
    public async Task Handle(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        var existingVendorProduct = await vendorProductRepository.GetBySkuAsync(
            Text.From(notification.Model.Sku),
            cancellationToken
        );

        if (existingVendorProduct is not null)
            throw new InvalidOperationException(
                $"Vendor product with SKU {notification.Model.Sku} already exists for vendor {notification.VendorId}"
            );

        var generatedEmbedding = await embeddingGenerator.GenerateAsync(
            notification.Model.ToEmbeddingFormat(),
            cancellationToken: cancellationToken
        );

        var embedding = generatedEmbedding.ToPgVector();

        var targetWithEmbedding = new VendorProductContextRequest(
            notification.VendorId,
            notification.Model,
            embedding
        );

        var candidates = await contextProviderService.GetContextAsync(
            targetWithEmbedding,
            cancellationToken
        );

        var promptData = new VendorProductMatchRequest(notification.Model, candidates);

        var prompt = promptBuilder.BuildMessages(promptData);

        var schema = JsonSerializerOptions
            .Default.GetJsonSchemaAsNode(typeof(VendorProductMatchResponse))
            .ToJsonString();

        prompt = prompt.Append(
            new ChatMessage(
                ChatRole.System,
                $"""
                    You must respond ONLY with valid JSON matching this schema exactly:
                    {schema}
                    Do not include any explanation or markdown. Return only the JSON object.
                """
            )
        );

        var chatOptions = new ChatOptions
        {
            MaxOutputTokens = 8000,
            ResponseFormat = ChatResponseFormat.Json,
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.Medium },
        };

        var match = await chatClient.GetResponseAsync(
            prompt,
            chatOptions,
            cancellationToken: cancellationToken
        );

        var result =
            JsonSerializer.Deserialize<VendorProductMatchResponse>(
                match.Text,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? throw new InvalidOperationException("Failed to deserialize AI response");

        ProductId? possibleProductId = result.ProductId.HasValue
            ? ProductId.From(result.ProductId.Value)
            : null;

        existingVendorProduct = possibleProductId.HasValue
            ? await vendorProductRepository.GetByVendorIdAndProductId(
                notification.VendorId,
                possibleProductId.Value,
                cancellationToken
            )
            : null;

        if (existingVendorProduct is not null)
            return;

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
}
