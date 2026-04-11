using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class StockAdjustmentLineConfiguration : IEntityTypeConfiguration<StockAdjustmentLine>
{
    public void Configure(EntityTypeBuilder<StockAdjustmentLine> builder)
    {
        builder.ToTable("StockAdjustmentLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Reason).HasMaxLength(500);
        builder.Property(l => l.BatchNumber).HasMaxLength(100);

        builder.Ignore(l => l.QuantityAfter);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.AdjustmentLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Location)
            .WithMany()
            .HasForeignKey(l => l.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.AdjustmentId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
