using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookOutLineConfiguration : IEntityTypeConfiguration<BookOutLine>
{
    public void Configure(EntityTypeBuilder<BookOutLine> builder)
    {
        builder.ToTable("BookOutLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.BatchNumber).HasMaxLength(100);
        builder.Property(l => l.Notes).HasMaxLength(1000);

        builder.Ignore(l => l.IsFullyPicked);
        builder.Ignore(l => l.OutstandingPickQuantity);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.BookOutLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.FromLocation)
            .WithMany()
            .HasForeignKey(l => l.FromLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.RfidScans)
            .WithOne(s => s.BookOutLine)
            .HasForeignKey(s => s.BookOutLineId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.BookOutId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
