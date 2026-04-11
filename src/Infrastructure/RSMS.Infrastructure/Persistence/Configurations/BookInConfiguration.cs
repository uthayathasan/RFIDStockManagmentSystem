using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookInConfiguration : IEntityTypeConfiguration<BookIn>
{
    public void Configure(EntityTypeBuilder<BookIn> builder)
    {
        builder.ToTable("BookIns");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BookInNumber).HasMaxLength(30).IsRequired();
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.ReceivedBy).HasMaxLength(256);
        builder.Property(b => b.Notes).HasMaxLength(2000);
        builder.Property(b => b.CreatedBy).HasMaxLength(256);
        builder.Property(b => b.UpdatedBy).HasMaxLength(256);
        builder.Property(b => b.DeletedBy).HasMaxLength(256);

        builder.HasIndex(b => b.BookInNumber).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.WarehouseId);
        builder.HasIndex(b => b.SupplierId);
        builder.HasIndex(b => b.PurchaseOrderId);

        builder.HasOne(b => b.Warehouse)
            .WithMany(w => w.BookIns)
            .HasForeignKey(b => b.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Supplier)
            .WithMany(s => s.BookIns)
            .HasForeignKey(b => b.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.PurchaseOrder)
            .WithMany(p => p.BookIns)
            .HasForeignKey(b => b.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ReceivingZone)
            .WithMany()
            .HasForeignKey(b => b.ReceivingZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Lines)
            .WithOne(l => l.BookIn)
            .HasForeignKey(l => l.BookInId)
            .OnDelete(DeleteBehavior.Cascade);

        // Direct FK uses Restrict to avoid SQL Server's "multiple cascade paths"
        // error. Cascade still flows through Lines → Scans (SetNull on BookInLineId).
        builder.HasMany(b => b.RfidScans)
            .WithOne(s => s.BookIn)
            .HasForeignKey(s => s.BookInId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(b => b.DomainEvents);

        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
