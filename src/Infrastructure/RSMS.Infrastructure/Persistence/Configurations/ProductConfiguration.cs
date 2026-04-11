using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.SKU)
            .HasColumnName("Sku")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.SubCategory).HasMaxLength(100);
        builder.Property(p => p.Brand).HasMaxLength(100);
        builder.Property(p => p.UnitOfMeasure).HasMaxLength(20);
        builder.Property(p => p.UnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(p => p.CostPrice).HasColumnType("decimal(18,4)");
        builder.Property(p => p.Weight).HasColumnType("decimal(18,4)");
        builder.Property(p => p.DimensionLength).HasColumnType("decimal(18,4)");
        builder.Property(p => p.DimensionWidth).HasColumnType("decimal(18,4)");
        builder.Property(p => p.DimensionHeight).HasColumnType("decimal(18,4)");
        builder.Property(p => p.DimensionUnit).HasMaxLength(10);
        builder.Property(p => p.ImageUrl).HasMaxLength(500);
        builder.Property(p => p.Barcode).HasMaxLength(100);
        builder.Property(p => p.CreatedBy).HasMaxLength(256);
        builder.Property(p => p.UpdatedBy).HasMaxLength(256);
        builder.Property(p => p.DeletedBy).HasMaxLength(256);

        builder.HasIndex(p => p.SKU).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(p => p.Barcode).HasFilter("[Barcode] IS NOT NULL");
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.IsActive);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Ignore(p => p.DomainEvents);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
