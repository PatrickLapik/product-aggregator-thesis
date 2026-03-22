using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using ProductAggregator.Infrastructure.Data.ModelConfigurations;

namespace ProductAggregator.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductNutrition> ProductNutritions => Set<ProductNutrition>();
    public DbSet<VendorProduct> VendorProducts => Set<VendorProduct>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Media> Media => Set<Media>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<MeasurementUnit> MeasurementUnits => Set<MeasurementUnit>();
    public DbSet<UnitAmount> UnitAmounts => Set<UnitAmount>();
    public DbSet<ProductCategoryEF> ProductCategories => Set<ProductCategoryEF>();
    public DbSet<OutboxMessagesEF> OutboxMessages => Set<OutboxMessagesEF>();
    public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();
    public DbSet<ShoppingCartItem> ShoppingCartItems => Set<ShoppingCartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.HasPostgresExtension("btree_gin");
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.RegisterAllInVogenEfCoreConverters();
    }

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTimestamps()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            var hasCreatedAt = entry.Metadata.FindProperty("CreatedAt") != null;
            var hasUpdatedAt = entry.Metadata.FindProperty("UpdatedAt") != null;

            if (!hasCreatedAt || !hasUpdatedAt)
                continue;

            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedAt").CurrentValue = utcNow;
                entry.Property("UpdatedAt").CurrentValue = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property("CreatedAt").IsModified = false;
                entry.Property("UpdatedAt").CurrentValue = utcNow;
            }
        }
    }
}
