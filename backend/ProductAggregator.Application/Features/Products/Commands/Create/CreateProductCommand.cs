namespace ProductAggregator.Application.Features.Products.Commands.Create;

using MediatR;
using ProductAggregator.Domain.Entities.ProductAggregate;

public record CreateProductCommand(string? Ean) : IRequest<ProductId>;
