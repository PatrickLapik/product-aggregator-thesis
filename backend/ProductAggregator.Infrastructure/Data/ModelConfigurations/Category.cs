using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class CategoryEFTypeConfig : IEntityTypeConfiguration<CategoryEF>
{
    public void Configure(EntityTypeBuilder<CategoryEF> builder)
    {
        builder
            .Property(e => e.Name)
            .IsRequired();
        
        builder
            .Property(e => e.Embedding)
            .HasColumnType("vector(768)");
        
        builder
            .HasIndex(e => e.Name)
            .HasMethod("gin")
            .HasOperators("gin_trgm_ops");
        
        builder
            .HasData()
    } 
}