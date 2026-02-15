using ProductAggregator.Domain.Entities.CategoryAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface ICategoryRepository
{
    Task<CategoryId> CreateAsync(Category category, CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(
        CategoryId categoryId,
        CancellationToken cancellationToken = default
    );
}
