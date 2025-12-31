using MediatR;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using Microsoft.Extensions.AI;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Common;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IUnitOfWork uow,
    IVendorProductRepository vendorProductRepository,
    IProductRepository productRepository,
    IPriceRepository priceRepository,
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
            uow.TrackAggregate(existingVendorProduct);

            var currentPrice = await priceRepository
                .GetCurrentPriceAsync(existingVendorProduct.VendorId, existingVendorProduct.ProductId, cancellationToken);

            uow.TrackAggregate(currentPrice);
            
            var price = command.VendorProduct.Price;

            var hasChanged = 
                currentPrice.Amount.Value != price.Amount ||
                currentPrice.PriceMultiplier.Value != price.PriceMulitplier ||
                currentPrice.Type != price.Type;
            
            if (hasChanged)
            {
                var newPrice = new Price(
                    PriceId.From(Guid.NewGuid()),
                    existingVendorProduct.VendorId,
                    existingVendorProduct.ProductId,
                    PriceAmount.From(command.VendorProduct.Price.Amount),
                    PriceMultiplier.From(command.VendorProduct.Price.PriceMulitplier),
                    command.VendorProduct.Price.Type,
                    DateTime.UtcNow
                );
                
                currentPrice.Expire();
                
                await priceRepository.UpdateAsync(currentPrice, cancellationToken);
                
                await priceRepository.CreateAsync(newPrice, cancellationToken);
                
                uow.TrackAggregate(newPrice);
            }
            
            await uow.SaveChangesAsync(cancellationToken);
            
            return;
        }
        
        // Product? existingProduct = null;
        
        // var ean = command.VendorProduct.Product?.Ean;
        
        // if (ean is not null)
        //     existingProduct = await productRepository
        //         .GetByEanAsync(ean, cancellationToken);
        
        // var embedding = await embeddingGenerator
        //     .GenerateAsync(command.VendorProduct.ToEmbeddingFormat(), cancellationToken: cancellationToken);
        
        // if (existingProduct is null)
        // {
        //     var searchable = new CreateVendorProductModelWithEmbedding(
        //         command.VendorProduct,
        //         new Pgvector.Vector(embedding.Vector)
        //     );

        //     var canditates = await contextProviderService
        //         .GetSimilarVendorProductsAsync(searchable, cancellationToken);
            
        //     var promptData = new VendorProductMatchRequest()
        //     {
        //         Target = command.VendorProduct,
        //         Canditates = canditates 
        //     };
            
        //     var prompt = promptBuilder.BuildMessages(promptData);
            
        //     var match = await chatClient
        //         .GetResponseAsync<VendorProductMatchResponse>(prompt, cancellationToken: cancellationToken);
            
        //     if (match.Result.ProductId.HasValue)
        //         existingProduct = await productRepository
        //             .GetById(ProductId.From(match.Result.ProductId.Value), cancellationToken);
        // }
        
        // if (existingProduct is null)
        // {
        //     var product = command.VendorProduct.ToProductAggregate();

        //     await productRepository.CreateAsync(product, cancellationToken);
        //     // create categories, upload media to R2
        //     existingProduct = product;
        // }
        
        // Text? title = command.VendorProduct.Title is not null 
        //     ? Text.From(command.VendorProduct.Title) : null;

        // Text? description = command.VendorProduct.Description is not null 
        //     ? Text.From(command.VendorProduct.Description) : null;
        
        // VendorId vendorId = VendorId.From(command.VendorId);
        
        // var vendorProduct = new VendorProduct(
        //     vendorId, 
        //     existingProduct.Id,
        //     Url.From(command.VendorProduct.Url),
        //     new Pgvector.Vector(embedding.Vector),
        //     Text.From(command.VendorProduct.Sku),
        //     title,
        //     description
        // );
        
        // var productPrice = new Price(
        //     PriceId.From(Guid.NewGuid()),
        //     vendorId,
        //     existingProduct.Id,
        //     PriceAmount.From(command.VendorProduct.Price.Amount),
        //     PriceMultiplier.From(command.VendorProduct.Price.PriceMulitplier),
        //     command.VendorProduct.Price.Type,
        //     DateTime.UtcNow
        // );
        
        // await vendorProductRepository.CreateAsync(vendorProduct, cancellationToken);
        
        // // await priceRepository.CreateAsync(productPrice, cancellationToken);

        // await uow.SaveChangesAsync(cancellationToken); 
        
        // return;
    }
}