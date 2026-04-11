using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Domain.Entities;
using ApplicationUser = RSMS.Infrastructure.Persistence.Identity.ApplicationUser;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("NotificationPreferences");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.UserId).HasMaxLength(450).IsRequired();
        builder.Property(n => n.AlertType).HasConversion<string>().HasMaxLength(30);

        // The domain navigation property User points at the POCO Domain.Entities.ApplicationUser,
        // which is ignored on the model. Ignore that navigation and map the relationship to the
        // real Identity user class by FK.
        builder.Ignore(n => n.User);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => new { n.UserId, n.AlertType }).IsUnique();

        builder.Ignore(n => n.DomainEvents);
    }
}
