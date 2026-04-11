using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockCountConfiguration : IEntityTypeConfiguration<StockCount>
{
    public void Configure(EntityTypeBuilder<StockCount> builder)
    {
        builder.ToTable("StockCounts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CountNumber).HasMaxLength(30).IsRequired();
        builder.Property(c => c.CountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.CountedBy).HasMaxLength(256);
        builder.Property(c => c.ApprovedBy).HasMaxLength(256);
        builder.Property(c => c.CreatedBy).HasMaxLength(256);
        builder.Property(c => c.UpdatedBy).HasMaxLength(256);
        builder.Property(c => c.DeletedBy).HasMaxLength(256);

        builder.HasIndex(c => c.CountNumber).IsUnique();
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.WarehouseId);

        builder.HasOne(c => c.Warehouse)
            .WithMany(w => w.StockCounts)
            .HasForeignKey(c => c.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Zone)
            .WithMany()
            .HasForeignKey(c => c.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Lines)
            .WithOne(l => l.Count)
            .HasForeignKey(l => l.CountId)
            .OnDelete(DeleteBehavior.Cascade);

        // Direct FK uses Restrict to avoid SQL Server's "multiple cascade paths"
        // error. Cascade still flows through Lines → Scans (SetNull on CountLineId).
        builder.HasMany(c => c.RfidScans)
            .WithOne(s => s.Count)
            .HasForeignKey(s => s.CountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(c => c.DomainEvents);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
