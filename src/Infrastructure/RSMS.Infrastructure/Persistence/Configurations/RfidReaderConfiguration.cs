using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class RfidReaderConfiguration : IEntityTypeConfiguration<RfidReader>
{
    public void Configure(EntityTypeBuilder<RfidReader> builder)
    {
        builder.ToTable("RfidReaders");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReaderType).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.SerialNumber).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Manufacturer).HasMaxLength(100);
        builder.Property(r => r.Model).HasMaxLength(100);
        builder.Property(r => r.IpAddress).HasMaxLength(45);
        builder.Property(r => r.CreatedBy).HasMaxLength(256);
        builder.Property(r => r.UpdatedBy).HasMaxLength(256);

        builder.HasIndex(r => r.SerialNumber).IsUnique();
        builder.HasIndex(r => r.WarehouseId);
        builder.HasIndex(r => r.ZoneId);
        builder.HasIndex(r => r.Status);

        builder.Ignore(r => r.DomainEvents);
    }
}
