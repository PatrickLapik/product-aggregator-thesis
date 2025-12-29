using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class OutboxMessagesTypeConfig : IEntityTypeConfiguration<OutboxMessagesEF>
{
    public void Configure(EntityTypeBuilder<OutboxMessagesEF> builder)
    {
        builder
            .Property(x => x.Content)
            .HasColumnType("jsonb");
        
        builder
            .Property(x => x.Error)
            .HasColumnType("text");
    } 
}