using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class PurchaseOrderLineConfiguration : IEntityTypeConfiguration<PurchaseOrderLine>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        builder.ToTable("PurchaseOrderLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.UnitPrice).HasColumnType("decimal(18,4)");

        builder.Ignore(l => l.RemainingQuantity);
        builder.Ignore(l => l.LineTotal);
        builder.Ignore(l => l.IsFullyReceived);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.PurchaseOrderLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.PurchaseOrderId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
