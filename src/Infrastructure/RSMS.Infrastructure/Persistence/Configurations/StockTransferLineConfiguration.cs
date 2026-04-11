using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockTransferLineConfiguration : IEntityTypeConfiguration<StockTransferLine>
{
    public void Configure(EntityTypeBuilder<StockTransferLine> builder)
    {
        builder.ToTable("StockTransferLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.BatchNumber).HasMaxLength(100);

        builder.Ignore(l => l.IsFullyTransferred);
        builder.Ignore(l => l.OutstandingQuantity);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.TransferLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.FromLocation)
            .WithMany()
            .HasForeignKey(l => l.FromLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.ToLocation)
            .WithMany()
            .HasForeignKey(l => l.ToLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.RfidScans)
            .WithOne(s => s.TransferLine)
            .HasForeignKey(s => s.TransferLineId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.TransferId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
