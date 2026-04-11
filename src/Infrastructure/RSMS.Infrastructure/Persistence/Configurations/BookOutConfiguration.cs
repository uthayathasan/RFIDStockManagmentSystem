using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookOutConfiguration : IEntityTypeConfiguration<BookOut>
{
    public void Configure(EntityTypeBuilder<BookOut> builder)
    {
        builder.ToTable("BookOuts");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BookOutNumber).HasMaxLength(30).IsRequired();
        builder.Property(b => b.SalesOrderNumber).HasMaxLength(30);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.PickedBy).HasMaxLength(256);
        builder.Property(b => b.PackedBy).HasMaxLength(256);
        builder.Property(b => b.ShippedBy).HasMaxLength(256);
        builder.Property(b => b.Notes).HasMaxLength(2000);
        builder.Property(b => b.DeliveryMethod).HasMaxLength(100);
        builder.Property(b => b.TrackingNumber).HasMaxLength(100);
        builder.Property(b => b.CreatedBy).HasMaxLength(256);
        builder.Property(b => b.UpdatedBy).HasMaxLength(256);
        builder.Property(b => b.DeletedBy).HasMaxLength(256);

        builder.HasIndex(b => b.BookOutNumber).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.WarehouseId);
        builder.HasIndex(b => b.CustomerId);

        builder.HasOne(b => b.Warehouse)
            .WithMany(w => w.BookOuts)
            .HasForeignKey(b => b.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Customer)
            .WithMany(c => c.BookOuts)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ShippingZone)
            .WithMany()
            .HasForeignKey(b => b.ShippingZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Lines)
            .WithOne(l => l.BookOut)
            .HasForeignKey(l => l.BookOutId)
            .OnDelete(DeleteBehavior.Cascade);

        // Direct FK uses Restrict to avoid SQL Server's "multiple cascade paths"
        // error. Cascade still flows through Lines → Scans (SetNull on BookOutLineId).
        builder.HasMany(b => b.RfidScans)
            .WithOne(s => s.BookOut)
            .HasForeignKey(s => s.BookOutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(b => b.DomainEvents);

        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
