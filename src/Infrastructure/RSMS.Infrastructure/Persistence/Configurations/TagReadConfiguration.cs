using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class TagReadConfiguration : IEntityTypeConfiguration<TagRead>
{
    public void Configure(EntityTypeBuilder<TagRead> builder)
    {
        builder.ToTable("TagReads");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EPC)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(e => e.ReaderSerialNumber)
            .HasMaxLength(100);

        builder.Property(e => e.RSSI)
            .HasColumnType("decimal(8,2)");

        builder.HasOne(e => e.Reader)
            .WithMany()
            .HasForeignKey(e => e.ReaderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Tag)
            .WithMany()
            .HasForeignKey(e => e.TagId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => e.EPC);
        builder.HasIndex(e => e.ReaderId);
        builder.HasIndex(e => e.ScannedAt);
        builder.HasIndex(e => e.TagId);
    }
}
