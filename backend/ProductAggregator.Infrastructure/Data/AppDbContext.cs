using Microsoft.EntityFrameworkCore;
using ProductAggregator.Infrastructure.Data.Models;
using ProductAggregator.Infrastructure.Data;


namespace ProductAggregator.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ScrapeLogEF> ScrapeLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseModel).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseModel.CreatedAt))
                    .HasDefaultValueSql("NOW()");
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        
        configurationBuilder.RegisterAllInVogenEfCoreConverters();
    }

}