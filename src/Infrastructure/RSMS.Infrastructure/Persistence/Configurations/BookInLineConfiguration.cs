using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class BookInLineConfiguration : IEntityTypeConfiguration<BookInLine>
{
    public void Configure(EntityTypeBuilder<BookInLine> builder)
    {
        builder.ToTable("BookInLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.BatchNumber).HasMaxLength(100);
        builder.Property(l => l.Notes).HasMaxLength(1000);

        builder.Ignore(l => l.IsFullyReceived);
        builder.Ignore(l => l.OutstandingQuantity);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.BookInLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Location)
            .WithMany()
            .HasForeignKey(l => l.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.RfidScans)
            .WithOne(s => s.BookInLine)
            .HasForeignKey(s => s.BookInLineId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.BookInId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
