using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductNutritionEFTypeConfiguration : IEntityTypeConfiguration<ProductNutrition>
{
    public void Configure(EntityTypeBuilder<ProductNutrition> builder)
    {
        var fields = new Expression<Func<ProductNutrition, NutrientAmount?>>[]
        {
            e => e.Alcohol,    
            e => e.Calories,
            e => e.Carbohydrates,
            e => e.Fat,
            e => e.Fiber,
            e => e.Proteins,
            e => e.Sugars,
        };

        foreach(var field in fields)
        {
            builder
                .Property(field)
                .HasDefaultValue(null);
        }
    } 
}