using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.ShoppingCartAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ShoppingCartTypeConfiguration : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasMany<ShoppingCartItem>().WithOne().HasForeignKey(i => i.ShoppingCartId);

        builder.HasShadowTimestamps();
    }
}
