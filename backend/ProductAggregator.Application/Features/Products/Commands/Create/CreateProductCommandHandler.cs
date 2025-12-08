namespace ProductAggregator.Application.Features.Products.Commands.Create;

using MediatR;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

public class CreateProductCommandHandler(IProductRepository repo) : IRequestHandler<CreateProductCommand, ProductId>
{
    public async Task<ProductId> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(
            ProductId.From(Guid.NewGuid()),
            command.Ean != null ? Ean.From(command.Ean) : null
        );
        
        var productId =  await repo.CreateAsync(product, cancellationToken);
        
        return productId;
    }
}