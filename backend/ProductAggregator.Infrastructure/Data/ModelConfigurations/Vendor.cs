using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class VendorTypeConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(255).IsRequired();

        builder.Property(e => e.WebsiteUrl).IsRequired();

        builder.HasShadowTimestamps();

        builder.HasData(
            new
            {
                Id = VendorId.From(Guid.Parse("11111111-1111-1111-1111-111111111100")),
                Name = VendorName.From("rimi"),
                WebsiteUrl = Url.From("https://www.rimi.ee"),
                LogoUrl = "/vendors/rimi-logo.svg",
            },
            new
            {
                Id = VendorId.From(Guid.Parse("22222222-2222-2222-2222-222222222100")),
                Name = VendorName.From("selver"),
                WebsiteUrl = Url.From("https://www.selver.ee"),
                LogoUrl = "/vendors/selver-logo.svg",
            },
            new
            {
                Id = VendorId.From(Guid.Parse("33333333-3333-3333-3333-333333332100")),
                Name = VendorName.From("prisma"),
                WebsiteUrl = Url.From("https://www.prismamarket.ee"),
                LogoUrl = "/vendors/prisma-logo.svg",
            },
            new
            {
                Id = VendorId.From(Guid.Parse("44444444-4444-4444-4444-444444442100")),
                Name = VendorName.From("coop"),
                WebsiteUrl = Url.From("https://coophaapsalu.ee"),
                LogoUrl = "/vendors/coop-logo.svg",
            },
            new
            {
                Id = VendorId.From(Guid.Parse("55555555-5555-5555-5555-555555552100")),
                Name = VendorName.From("a1000"),
                WebsiteUrl = Url.From("https://a1000market.ee/"),
                LogoUrl = "/vendors/a1000-logo.png",
            }
        );
    }
}
