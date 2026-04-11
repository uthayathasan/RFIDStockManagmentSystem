using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockTransferRfidScanConfiguration : IEntityTypeConfiguration<StockTransferRfidScan>
{
    public void Configure(EntityTypeBuilder<StockTransferRfidScan> builder)
    {
        builder.ToTable("StockTransferRfidScans");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.ScanType).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(s => s.Tag)
            .WithMany(t => t.TransferScans)
            .HasForeignKey(s => s.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Reader)
            .WithMany()
            .HasForeignKey(s => s.ReaderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.TransferId);
        builder.HasIndex(s => s.TagId);
        builder.HasIndex(s => s.ScannedAt);

        builder.Ignore(s => s.DomainEvents);
    }
}
