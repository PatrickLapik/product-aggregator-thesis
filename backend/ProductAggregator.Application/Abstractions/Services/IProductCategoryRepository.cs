using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Abstractions.Services;

public interface IProductCategoryRepository
{
    Task<bool> HasCategoriesAsync(
        ProductId productId,
        CancellationToken cancellationToken = default
    );

    Task LinkAsync(
        ProductId productId,
        CategoryId categoryId,
        CancellationToken cancellationToken = default
    );
}
