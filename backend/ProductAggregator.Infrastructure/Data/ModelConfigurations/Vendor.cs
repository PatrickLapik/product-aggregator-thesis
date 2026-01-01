using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class VendorTypeConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder
            .Property(e => e.Name) 
            .HasMaxLength(255)
            .IsRequired();
        
        builder
            .Property(e => e.WebsiteUrl)
            .IsRequired();
        
        builder
            .HasShadowTimestamps();
    } 
}