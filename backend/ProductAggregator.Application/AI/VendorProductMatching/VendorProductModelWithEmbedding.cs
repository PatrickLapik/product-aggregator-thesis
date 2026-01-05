using Pgvector;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductModelWithEmbedding(
    VendorId VendorId,
    VendorProductModel Model,
    Vector Embedding
);