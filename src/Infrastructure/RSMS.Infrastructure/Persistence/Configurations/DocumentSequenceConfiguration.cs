using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RSMS.Infrastructure.Persistence.Models;

namespace RSMS.Infrastructure.Persistence.Configurations;

internal sealed class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    public void Configure(EntityTypeBuilder<DocumentSequence> builder)
    {
        builder.ToTable("DocumentSequences");

        builder.HasKey(s => new { s.Prefix, s.DateBucket });

        builder.Property(s => s.Prefix).HasMaxLength(10).IsRequired();
        builder.Property(s => s.DateBucket).HasMaxLength(8).IsRequired();
        builder.Property(s => s.LastNumber).IsRequired();
        builder.Property(s => s.RowVersion).IsRowVersion();
    }
}
