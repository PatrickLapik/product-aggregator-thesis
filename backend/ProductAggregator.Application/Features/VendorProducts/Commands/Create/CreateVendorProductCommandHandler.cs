using MediatR;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using Microsoft.Extensions.AI;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IVendorProductRepository vendorProductRepository,
    IProductRepository productRepository,
    IContextProviderService contextProviderService,
    IPrompt<VendorProductMatchRequest> promptBuilder,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IChatClient chatClient
    ) : IRequestHandler<CreateVendorProductCommand>
{
    public async Task Handle(CreateVendorProductCommand command, CancellationToken cancellationToken)
    {
        var existingVendorProduct = await vendorProductRepository
            .GetBySkuAsync(command.VendorProduct.Sku, cancellationToken);
        
        if (existingVendorProduct is not null)
        {
            // Update price here and early return
        }
        
        Product? existingProduct = null;
        
        var ean = command.VendorProduct.Product?.Ean;
        
        if (ean is not null)
            existingProduct = await productRepository
                .GetByEanAsync(ean, cancellationToken);
        
        var embedding = await embeddingGenerator
            .GenerateAsync(command.VendorProduct.ToEmbeddingFormat(), cancellationToken: cancellationToken);
        
        if (existingProduct is null)
        {
            var searchable = new CreateVendorProductModelWithEmbedding(
                command.VendorProduct,
                new Pgvector.Vector(embedding.Vector)
            );

            var canditates = await contextProviderService
                .GetSimilarVendorProductsAsync(searchable, cancellationToken);
            
            var promptData = new VendorProductMatchRequest()
            {
                Target = command.VendorProduct,
                Canditates = canditates 
            };
            
            var prompt = promptBuilder.BuildMessages(promptData);
            
            var match = await chatClient
                .GetResponseAsync<VendorProductMatchResponse>(prompt, cancellationToken: cancellationToken);
            
            if (match.Result.ProductId.HasValue)
                existingProduct = await productRepository
                    .GetById(ProductId.From(match.Result.ProductId.Value), cancellationToken);
        }
        
        if (existingProduct is null)
        {
            var product = command.VendorProduct.ToProductAggregate();

            await productRepository.CreateAsync(product, cancellationToken);
            existingProduct = product;
        }
        
        // Creation pipeline here if not found even with AI
        // Create product, add categories, upload new media to R2, add vendor product, price
    }
}