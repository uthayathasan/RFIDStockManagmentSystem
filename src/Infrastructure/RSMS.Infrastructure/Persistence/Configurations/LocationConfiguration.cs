using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.LocationCode).HasMaxLength(50).IsRequired();
        builder.Property(l => l.LocationType).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.CreatedBy).HasMaxLength(256);
        builder.Property(l => l.UpdatedBy).HasMaxLength(256);
        builder.Property(l => l.DeletedBy).HasMaxLength(256);

        builder.HasIndex(l => new { l.ZoneId, l.LocationCode })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        builder.HasIndex(l => l.LocationType);

        builder.HasMany(l => l.InventoryRecords)
            .WithOne(i => i.Location)
            .HasForeignKey(i => i.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(l => l.DomainEvents);

        builder.HasQueryFilter(l => !l.IsDeleted);
    }
}
