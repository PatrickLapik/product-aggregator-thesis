using MediatR;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.IntegrationEvents.VendorProduct.Handlers;

public class VendorProductMatchNotFoundViaEanHandler(
    IProductRepository productRepository,
    IContextProviderService contextProviderService,
    IPrompt<VendorProductMatchRequest> promptBuilder,
    IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IVendorProductCreationService vendorProductCreationService
) : INotificationHandler<VendorProductMatchNotFoundViaEanIntegrationEvent>
{
    public async Task Handle(VendorProductMatchNotFoundViaEanIntegrationEvent notification, CancellationToken cancellationToken)
    {
        var embedding = await embeddingGenerator
            .GenerateAsync(notification.Model.ToEmbeddingFormat(), cancellationToken: cancellationToken);
        
        var targetWithEmbedding = new VendorProductModelWithEmbedding(
            notification.Model,
            embedding.ToPgVector()
        );
        
        var canditates = await contextProviderService
            .GetSimilarVendorProductsAsync(targetWithEmbedding, cancellationToken);
        
        var promptData = new VendorProductMatchRequest
        {
            Target = notification.Model,
            Canditates = canditates
        };
        
        var prompt = promptBuilder.BuildMessages(promptData);
        
        var match = await chatClient
            .GetResponseAsync<VendorProductMatchResponse>(prompt, cancellationToken: cancellationToken);
        
        var existingProduct = match.Result.ProductId != null ? await productRepository 
            .GetById(match.Result.ProductId.Value, cancellationToken) : null;
        
        var productId = existingProduct != null ? existingProduct.Id : ProductId.From(Guid.NewGuid());

        await vendorProductCreationService.CreateVendorProductAsync(
            notification.VendorId,
            productId,
            notification.Model,
            embedding.ToPgVector(),
            cancellationToken
        );
    }
}