using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockCountLineConfiguration : IEntityTypeConfiguration<StockCountLine>
{
    public void Configure(EntityTypeBuilder<StockCountLine> builder)
    {
        builder.ToTable("StockCountLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Notes).HasMaxLength(1000);

        builder.Ignore(l => l.Variance);
        builder.Ignore(l => l.VariancePercentage);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.CountLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Location)
            .WithMany()
            .HasForeignKey(l => l.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.RfidScans)
            .WithOne(s => s.CountLine)
            .HasForeignKey(s => s.CountLineId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.CountId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
