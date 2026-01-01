using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProductAggregator.Infrastructure.Data.Extensions;

public static class EntityTypeBuilderExtension
{
    public static EntityTypeBuilder HasShadowTimestamps(this EntityTypeBuilder builder)
    {
        builder
            .Property<DateTime>("CreatedAt");
        
        builder
            .Property<DateTime>("UpdatedAt");
        
        return builder;
    } 
}