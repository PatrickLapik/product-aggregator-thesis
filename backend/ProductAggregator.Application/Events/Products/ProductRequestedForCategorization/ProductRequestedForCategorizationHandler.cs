using MediatR;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.AI.ProductCategorization;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.CategoryAggregate;

namespace ProductAggregator.Application.Events.Products.ProductRequestedForCategorization;

public class CategorizeProductHandler(
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    ICategoryRepository categoryRepository,
    IProductCategoryRepository productCategoryRepository,
    IContextProviderService<
        ProductCategorizationContextRequest,
        ProductCategorizationContextResponse
    > contextProviderService,
    IPrompt<ProductCategorizationRequest> promptBuilder,
    IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IUnitOfWork unitOfWork
) : INotificationHandler<ProductRequestedForCategorizationEvent>
{
    public async Task Handle(
        ProductRequestedForCategorizationEvent command,
        CancellationToken cancellationToken
    )
    {
        var product =
            await productRepository.GetById(command.ProductId, cancellationToken)
            ?? throw new InvalidOperationException($"Product {command.ProductId} does not exist.");

        // Early-exit: check if product already has categories
        if (
            await productCategoryRepository.HasCategoriesAsync(command.ProductId, cancellationToken)
        )
            return;

        // Get title/description from the best vendor product for this product
        var vendorProducts = await vendorProductRepository.GetByProductIdAsync(
            command.ProductId,
            cancellationToken
        );

        var bestVendorProduct =
            vendorProducts.FirstOrDefault()
            ?? throw new InvalidOperationException(
                $"No vendor products found for product {command.ProductId}."
            );

        var title = bestVendorProduct?.Title?.Value ?? "";
        var description = bestVendorProduct?.Description?.Value ?? "";
        var vendorCategory = product.Meta?.Category ?? "";
        var embedding = bestVendorProduct!.Embedding;

        var contextRequest = new ProductCategorizationContextRequest(
            title,
            description,
            vendorCategory,
            embedding
        );
        var contextResponse = await contextProviderService.GetContextAsync(
            contextRequest,
            cancellationToken
        );

        // Build prompt and call LLM
        var target = new ProductCategorizationTarget(title, description, vendorCategory);
        var promptData = new ProductCategorizationRequest(target, contextResponse);
        var prompt = promptBuilder.BuildMessages(promptData);

        var response = await chatClient.GetResponseAsync<ProductCategorizationResponse>(
            prompt,
            cancellationToken: cancellationToken
        );

        if (response.Result is null || response.Result.Categories.Count == 0)
            return;

        // Process results: create new categories and assign all
        // Track created categories by their NewCategoryName for ParentRef resolution
        var createdCategories = new Dictionary<string, CategoryId>(
            StringComparer.OrdinalIgnoreCase
        );

        // First pass: resolve all category IDs (create new ones as needed)
        var resolvedAssignments = new List<(CategoryId Id, CategoryAssignment Assignment)>();

        foreach (var assignment in response.Result.Categories)
        {
            CategoryId categoryId;

            switch (assignment.Action)
            {
                case CategorizationAction.Assign:
                {
                    if (!assignment.CategoryId.HasValue)
                        continue;

                    categoryId = CategoryId.From(assignment.CategoryId.Value);
                    break;
                }
                case CategorizationAction.Create:
                {
                    if (string.IsNullOrWhiteSpace(assignment.NewCategoryName))
                        continue;

                    // Resolve parent: either from an existing category or a previously created one
                    CategoryId? parentId = null;

                    if (assignment.ParentCategoryId.HasValue)
                    {
                        parentId = CategoryId.From(assignment.ParentCategoryId.Value);
                    }
                    else if (
                        !string.IsNullOrWhiteSpace(assignment.ParentRef)
                        && createdCategories.TryGetValue(
                            assignment.ParentRef,
                            out var parentFromRef
                        )
                    )
                    {
                        parentId = parentFromRef;
                    }

                    // Generate embedding for new category
                    var categoryEmbedding = await embeddingGenerator.GenerateAsync(
                        assignment.NewCategoryName,
                        cancellationToken: cancellationToken
                    );

                    categoryId = CategoryId.From(Guid.NewGuid());
                    var newCategory = new Category(
                        categoryId,
                        CategoryName.From(assignment.NewCategoryName),
                        categoryEmbedding.ToPgVector(),
                        parentId
                    );

                    await categoryRepository.CreateAsync(newCategory, cancellationToken);
                    createdCategories[assignment.NewCategoryName] = categoryId;
                    break;
                }
                default:
                    continue;
            }

            resolvedAssignments.Add((categoryId, assignment));
        }

        // Second pass: only link leaf categories (those not referenced as a parent by others)
        var parentCategoryIds = new HashSet<CategoryId>(
            resolvedAssignments
                .Where(a => a.Assignment.Action == CategorizationAction.Create)
                .Select(a =>
                {
                    if (a.Assignment.ParentCategoryId.HasValue)
                        return CategoryId.From(a.Assignment.ParentCategoryId.Value);

                    if (
                        !string.IsNullOrWhiteSpace(a.Assignment.ParentRef)
                        && createdCategories.TryGetValue(a.Assignment.ParentRef, out var parentId)
                    )
                        return parentId;

                    return (CategoryId?)null;
                })
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
        );

        foreach (var (categoryId, _) in resolvedAssignments)
        {
            if (parentCategoryIds.Contains(categoryId))
                continue;

            await productCategoryRepository.LinkAsync(
                command.ProductId,
                categoryId,
                cancellationToken
            );
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
