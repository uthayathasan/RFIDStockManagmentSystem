using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookOutRfidScanConfiguration : IEntityTypeConfiguration<BookOutRfidScan>
{
    public void Configure(EntityTypeBuilder<BookOutRfidScan> builder)
    {
        builder.ToTable("BookOutRfidScans");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(s => s.Tag)
            .WithMany(t => t.BookOutScans)
            .HasForeignKey(s => s.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Reader)
            .WithMany()
            .HasForeignKey(s => s.ReaderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => s.BookOutId);
        builder.HasIndex(s => s.TagId);
        builder.HasIndex(s => s.ScannedAt);

        builder.Ignore(s => s.DomainEvents);
    }
}
