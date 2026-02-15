using ProductAggregator.Application.Events.VendorProducts;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using UnitsNet;

namespace ProductAggregator.Application.Extensions;

public static class ProductModelExtension
{
    public static Product ToProductAggregate(
        this ProductModel model,
        ProductId? productId,
        MeasurementUnitId measurementUnitId
    )
    {
        productId ??= ProductId.From(Guid.NewGuid());
        var ean = model?.Ean;
        ProductNutrition? nutrition = null;
        ProductMeta? meta = null;
        UnitAmount? unitAmount = null;

        if (model?.Nutrition is { } n)
        {
            var nutritionId = ProductNutritionId.From(Guid.NewGuid());
            nutrition = new ProductNutrition(
                nutritionId,
                productId.Value,
                n.Fat.HasValue ? NutrientAmount.From(n.Fat.Value) : null,
                n.SaturatedFat.HasValue ? NutrientAmount.From(n.SaturatedFat.Value) : null,
                n.Carbohydrates.HasValue ? NutrientAmount.From(n.Carbohydrates.Value) : null,
                n.Sugars.HasValue ? NutrientAmount.From(n.Sugars.Value) : null,
                n.Fiber.HasValue ? NutrientAmount.From(n.Fiber.Value) : null,
                n.Proteins.HasValue ? NutrientAmount.From(n.Proteins.Value) : null,
                n.Salt.HasValue ? NutrientAmount.From(n.Salt.Value) : null,
                n.Sodium.HasValue ? NutrientAmount.From(n.Sodium.Value) : null,
                n.Alcohol.HasValue ? NutrientAmount.From(n.Alcohol.Value) : null,
                n.Calories.HasValue ? NutrientAmount.From(n.Calories.Value) : null
            );
        }

        if (model?.Meta is { } m)
            meta = new ProductMeta(
                m.Origin,
                m.Ingredients,
                m.Allergens,
                m.StorageConditionAndUse,
                m.Category
            );

        if (model?.UnitAmount is { } u)
            unitAmount = new(
                UnitAmountId.From(Guid.NewGuid()),
                productId.Value,
                measurementUnitId,
                u.Amount.HasValue ? UnitAmountValue.From(u.Amount.Value) : null
            );

        Product product = new(
            productId.Value,
            ean != null ? Ean.From(ean) : null,
            meta,
            nutrition,
            unitAmount
        );

        return product;
    }
}
