using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class ZoneConfiguration : IEntityTypeConfiguration<Zone>
{
    public void Configure(EntityTypeBuilder<Zone> builder)
    {
        builder.ToTable("Zones");

        builder.HasKey(z => z.Id);

        builder.Property(z => z.ZoneCode).HasMaxLength(50).IsRequired();
        builder.Property(z => z.Description).HasMaxLength(500);
        builder.Property(z => z.ZoneType).HasConversion<string>().HasMaxLength(20);
        builder.Property(z => z.CreatedBy).HasMaxLength(256);
        builder.Property(z => z.UpdatedBy).HasMaxLength(256);
        builder.Property(z => z.DeletedBy).HasMaxLength(256);

        builder.HasIndex(z => new { z.WarehouseId, z.ZoneCode })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        builder.HasIndex(z => z.ZoneType);

        builder.HasMany(z => z.Locations)
            .WithOne(l => l.Zone)
            .HasForeignKey(l => l.ZoneId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(z => z.InventoryRecords)
            .WithOne(i => i.Zone)
            .HasForeignKey(i => i.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(z => z.RfidReaders)
            .WithOne(r => r.Zone)
            .HasForeignKey(r => r.ZoneId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Ignore(z => z.DomainEvents);

        builder.HasQueryFilter(z => !z.IsDeleted);
    }
}
