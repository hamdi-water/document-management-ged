using GedBanque.Domain.Entities.Audit.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GedBanque.Infrastructure.Persistence.Configurations.Audit;

public sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> b)
    {
        b.ToTable("audit_events");
        b.HasKey(x => x.Id);

        b.Property(x => x.Timestamp).IsRequired();

        b.Property(x => x.ActorId).IsRequired().HasMaxLength(128);
        b.Property(x => x.Action).IsRequired().HasMaxLength(128);
        b.Property(x => x.ResourceType).IsRequired().HasMaxLength(128);
        b.Property(x => x.ResourceId).IsRequired().HasMaxLength(128);

        b.Property(x => x.Reason).HasMaxLength(512);

        b.HasIndex(x => x.Timestamp);
        b.HasIndex(x => new { x.ResourceType, x.ResourceId });

        b.Property(x => x.RowVersion).IsConcurrencyToken();
    }
}
