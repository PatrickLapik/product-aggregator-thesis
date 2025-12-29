using Microsoft.EntityFrameworkCore;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<VendorEF> Vendors { get; set; }
    public DbSet<ProductEF> Products { get; set; }
    public DbSet<ProductNutritionEf> ProductNutritions { get; set; }
    public DbSet<ProductVolumeEf> ProductVolumes { get; set; }
    public DbSet<VendorProductEF> VendorProducts { get; set; }
    public DbSet<CategoryEF> Categories { get; set; }
    public DbSet<MediaEF> Media { get; set; }
    public DbSet<ProductMediaEF> ProductMedia { get; set; }
    public DbSet<PriceEF> Prices { get; set; }
    public DbSet<OutboxMessagesEF> OutboxMessages { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.HasPostgresExtension("pg_trgm");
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

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.UpdatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }
}