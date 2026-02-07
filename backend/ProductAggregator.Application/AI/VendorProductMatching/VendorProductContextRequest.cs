using Pgvector;
using ProductAggregator.Application.Events.VendorProducts;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.AI.VendorProductMatching;

public record VendorProductContextRequest(
    VendorId VendorId,
    VendorProductModel Model,
    Vector Embedding
);
