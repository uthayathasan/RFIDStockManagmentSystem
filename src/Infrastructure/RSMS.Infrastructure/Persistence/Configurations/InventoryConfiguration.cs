using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("Inventory");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.CreatedBy).HasMaxLength(256);
        builder.Property(i => i.UpdatedBy).HasMaxLength(256);

        builder.Ignore(i => i.QuantityAvailable);

        builder.HasOne(i => i.Product)
            .WithMany(p => p.InventoryRecords)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => new { i.ProductId, i.WarehouseId, i.ZoneId, i.LocationId })
            .IsUnique()
            .HasDatabaseName("IX_Inventory_Product_Warehouse_Zone_Location");

        builder.HasIndex(i => i.ProductId);
        builder.HasIndex(i => i.WarehouseId);
        builder.HasIndex(i => i.LocationId);

        builder.Ignore(i => i.DomainEvents);
    }
}
