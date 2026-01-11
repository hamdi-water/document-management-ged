using GedBanque.Infrastructure.Messaging.Outbox.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GedBanque.Infrastructure.Persistence.Configurations.Outbox;

public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> b)
    {
        b.ToTable("outbox_messages");
        b.HasKey(x => x.Id);

        b.Property(x => x.Type).IsRequired().HasMaxLength(256);
        b.Property(x => x.PayloadJson).IsRequired();

        b.HasIndex(x => x.OccurredOn);
        b.HasIndex(x => x.ProcessedOn);
        b.HasIndex(x => x.NextRetryOn);
    }
}
