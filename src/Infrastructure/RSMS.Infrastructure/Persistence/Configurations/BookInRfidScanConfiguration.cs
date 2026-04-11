using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookInRfidScanConfiguration : IEntityTypeConfiguration<BookInRfidScan>
{
    public void Configure(EntityTypeBuilder<BookInRfidScan> builder)
    {
        builder.ToTable("BookInRfidScans");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(s => s.Tag)
            .WithMany(t => t.BookInScans)
            .HasForeignKey(s => s.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Reader)
            .WithMany()
            .HasForeignKey(s => s.ReaderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.BookInId);
        builder.HasIndex(s => s.TagId);
        builder.HasIndex(s => s.ScannedAt);

        builder.Ignore(s => s.DomainEvents);
    }
}
