using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ShoppingCartItemTypeConfiguration : IEntityTypeConfiguration<ShoppingCartItem>
{
    public void Configure(EntityTypeBuilder<ShoppingCartItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne<ShoppingCart>().WithMany(i => i.Items).HasForeignKey(i => i.ShoppingCartId);

        builder.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId);

        builder.HasIndex(x => new { x.ShoppingCartId, x.ProductId }).IsUnique();

        builder.Property(x => x.Quantity).HasColumnType("decimal(9,3)").IsRequired();

        builder.HasIndex(x => x.ShoppingCartId);

        builder.HasShadowTimestamps();
    }
}
