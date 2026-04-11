using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class SalesOrderLineConfiguration : IEntityTypeConfiguration<SalesOrderLine>
{
    public void Configure(EntityTypeBuilder<SalesOrderLine> builder)
    {
        builder.ToTable("SalesOrderLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.UnitPrice).HasColumnType("decimal(18,4)");

        builder.Ignore(l => l.LineTotal);
        builder.Ignore(l => l.IsFullyPicked);
        builder.Ignore(l => l.IsFullyShipped);

        builder.HasOne(l => l.Product)
            .WithMany(p => p.SalesOrderLines)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.SalesOrderId);
        builder.HasIndex(l => l.ProductId);

        builder.Ignore(l => l.DomainEvents);
    }
}
