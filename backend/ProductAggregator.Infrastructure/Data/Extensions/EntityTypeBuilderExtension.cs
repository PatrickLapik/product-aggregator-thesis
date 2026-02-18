using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProductAggregator.Infrastructure.Data.Extensions;

public static class EntityTypeBuilderExtension
{
    public static EntityTypeBuilder HasShadowTimestamps(this EntityTypeBuilder builder)
    {
        builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("NOW()");

        builder.Property<DateTime>("UpdatedAt").HasDefaultValueSql("NOW()");

        return builder;
    }
}
