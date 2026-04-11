using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AlertType).HasConversion<string>().HasMaxLength(30);
        builder.Property(a => a.Severity).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
        builder.Property(a => a.Message).HasMaxLength(2000).IsRequired();
        builder.Property(a => a.EntityType).HasMaxLength(100);
        builder.Property(a => a.ResolvedBy).HasMaxLength(256);

        builder.HasIndex(a => a.AlertType);
        builder.HasIndex(a => a.Severity);
        builder.HasIndex(a => a.IsRead);
        builder.HasIndex(a => a.IsResolved);
        builder.HasIndex(a => a.TriggeredAt);

        builder.Ignore(a => a.DomainEvents);
    }
}
