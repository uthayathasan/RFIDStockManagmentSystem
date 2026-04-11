using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockCountRfidScanConfiguration : IEntityTypeConfiguration<StockCountRfidScan>
{
    public void Configure(EntityTypeBuilder<StockCountRfidScan> builder)
    {
        builder.ToTable("StockCountRfidScans");

        builder.HasKey(s => s.Id);

        builder.HasOne(s => s.Tag)
            .WithMany(t => t.CountScans)
            .HasForeignKey(s => s.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Reader)
            .WithMany()
            .HasForeignKey(s => s.ReaderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.CountId);
        builder.HasIndex(s => s.TagId);
        builder.HasIndex(s => s.ScannedAt);

        builder.Ignore(s => s.DomainEvents);
    }
}
