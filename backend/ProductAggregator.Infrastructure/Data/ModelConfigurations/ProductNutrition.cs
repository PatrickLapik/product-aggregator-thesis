using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductNutritionEFTypeConfiguration : IEntityTypeConfiguration<ProductNutritionEf>
{
    public void Configure(EntityTypeBuilder<ProductNutritionEf> builder)
    {
        var fields = new Expression<Func<ProductNutritionEf, double?>>[]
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