using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class VendorEFTypeConfiguration : IEntityTypeConfiguration<VendorEF>
{
    public void Configure(EntityTypeBuilder<VendorEF> builder)
    {
        builder
            .Property(e => e.Name) 
            .HasMaxLength(255)
            .IsRequired();
        
        builder
            .Property(e => e.WebsiteUrl)
            .IsRequired();
    } 
}