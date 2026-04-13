using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.MovementType).HasConversion<string>().HasMaxLength(30);
        builder.Property(m => m.ReferenceNumber).HasMaxLength(50);
        builder.Property(m => m.RecordedBy).HasMaxLength(256);
        builder.Property(m => m.Notes).HasMaxLength(500);
        builder.Property(m => m.CreatedBy).HasMaxLength(256);
        builder.Property(m => m.UpdatedBy).HasMaxLength(256);

        builder.HasOne(m => m.Product)
            .WithMany()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Warehouse)
            .WithMany()
            .HasForeignKey(m => m.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Zone)
            .WithMany()
            .HasForeignKey(m => m.ZoneId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(m => m.Location)
            .WithMany()
            .HasForeignKey(m => m.LocationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(m => m.Tag)
            .WithMany()
            .HasForeignKey(m => m.TagId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(m => m.ProductId);
        builder.HasIndex(m => m.WarehouseId);
        builder.HasIndex(m => m.MovementDate);
        builder.HasIndex(m => m.MovementType);
        builder.HasIndex(m => m.ReferenceNumber);

        builder.Ignore(m => m.DomainEvents);
    }
}
