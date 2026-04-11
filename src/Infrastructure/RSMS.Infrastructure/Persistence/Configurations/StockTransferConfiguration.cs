using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockTransferConfiguration : IEntityTypeConfiguration<StockTransfer>
{
    public void Configure(EntityTypeBuilder<StockTransfer> builder)
    {
        builder.ToTable("StockTransfers");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransferNumber).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.RequestedBy).HasMaxLength(256);
        builder.Property(t => t.ApprovedBy).HasMaxLength(256);
        builder.Property(t => t.Notes).HasMaxLength(2000);
        builder.Property(t => t.Reason).HasMaxLength(500);
        builder.Property(t => t.CreatedBy).HasMaxLength(256);
        builder.Property(t => t.UpdatedBy).HasMaxLength(256);
        builder.Property(t => t.DeletedBy).HasMaxLength(256);

        builder.HasIndex(t => t.TransferNumber).IsUnique();
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.FromWarehouseId);
        builder.HasIndex(t => t.ToWarehouseId);

        builder.HasOne(t => t.FromWarehouse)
            .WithMany()
            .HasForeignKey(t => t.FromWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ToWarehouse)
            .WithMany()
            .HasForeignKey(t => t.ToWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.FromZone)
            .WithMany()
            .HasForeignKey(t => t.FromZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ToZone)
            .WithMany()
            .HasForeignKey(t => t.ToZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Lines)
            .WithOne(l => l.Transfer)
            .HasForeignKey(l => l.TransferId)
            .OnDelete(DeleteBehavior.Cascade);

        // Direct FK uses Restrict to avoid SQL Server's "multiple cascade paths"
        // error. Cascade still flows through Lines → Scans (SetNull on TransferLineId).
        builder.HasMany(t => t.RfidScans)
            .WithOne(s => s.Transfer)
            .HasForeignKey(s => s.TransferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(t => t.DomainEvents);

        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
