using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class RfidTagConfiguration : IEntityTypeConfiguration<RfidTag>
{
    public void Configure(EntityTypeBuilder<RfidTag> builder)
    {
        builder.ToTable("RfidTags");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.EPC)
            .HasColumnName("Epc")
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(t => t.TID).HasColumnName("Tid").HasMaxLength(128);
        builder.Property(t => t.SerialNumber).HasMaxLength(100);
        builder.Property(t => t.BatchNumber).HasMaxLength(100);
        builder.Property(t => t.TagType).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.CreatedBy).HasMaxLength(256);
        builder.Property(t => t.UpdatedBy).HasMaxLength(256);

        builder.HasIndex(t => t.EPC).IsUnique();
        builder.HasIndex(t => t.ProductId);
        builder.HasIndex(t => t.Status);

        builder.HasOne(t => t.Product)
            .WithMany(p => p.RfidTags)
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Ignore(t => t.DomainEvents);
    }
}
