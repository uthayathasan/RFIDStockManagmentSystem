using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Code).HasMaxLength(50).IsRequired();
        builder.Property(w => w.Name).HasMaxLength(200).IsRequired();
        builder.Property(w => w.Address).HasMaxLength(500);
        builder.Property(w => w.City).HasMaxLength(100);
        builder.Property(w => w.Country).HasMaxLength(100);
        builder.Property(w => w.ManagerName).HasMaxLength(150);
        builder.Property(w => w.ContactPhone).HasMaxLength(50);
        builder.Property(w => w.CreatedBy).HasMaxLength(256);
        builder.Property(w => w.UpdatedBy).HasMaxLength(256);
        builder.Property(w => w.DeletedBy).HasMaxLength(256);

        builder.HasIndex(w => w.Code).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(w => w.IsActive);

        builder.HasMany(w => w.Zones)
            .WithOne(z => z.Warehouse)
            .HasForeignKey(z => z.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(w => w.InventoryRecords)
            .WithOne(i => i.Warehouse)
            .HasForeignKey(i => i.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.RfidReaders)
            .WithOne(r => r.Warehouse)
            .HasForeignKey(r => r.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(w => w.DomainEvents);

        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}
