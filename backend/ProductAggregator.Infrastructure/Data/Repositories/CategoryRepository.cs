using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.CategoryAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task<CategoryId> CreateAsync(
        Category category,
        CancellationToken cancellationToken
    )
    {
        await context.Categories.AddAsync(category, cancellationToken);
        return category.Id;
    }

    public async Task<Category?> GetByIdAsync(
        CategoryId categoryId,
        CancellationToken cancellationToken
    )
    {
        return await context.Categories.FirstOrDefaultAsync(
            c => c.Id == categoryId,
            cancellationToken
        );
    }
}
