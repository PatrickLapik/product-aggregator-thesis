using Microsoft.EntityFrameworkCore;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductCategoryRepository(AppDbContext context) : IProductCategoryRepository
{
    public async Task<bool> HasCategoriesAsync(
        ProductId productId,
        CancellationToken cancellationToken
    )
    {
        return await context.ProductCategories.AnyAsync(
            pc => pc.ProductId == productId,
            cancellationToken
        );
    }

    public async Task LinkAsync(
        ProductId productId,
        CategoryId categoryId,
        CancellationToken cancellationToken
    )
    {
        context.ProductCategories.Add(
            new ProductCategoryEF { ProductId = productId, CategoryId = categoryId }
        );

        await Task.CompletedTask;
    }
}
