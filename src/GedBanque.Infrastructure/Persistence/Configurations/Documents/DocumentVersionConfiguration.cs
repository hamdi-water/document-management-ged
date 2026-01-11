using GedBanque.Domain.Entities.Documents.Versions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GedBanque.Infrastructure.Persistence.Configurations.Documents;

public sealed class DocumentVersionConfiguration : IEntityTypeConfiguration<DocumentVersion>
{
    public void Configure(EntityTypeBuilder<DocumentVersion> b)
    {
        b.ToTable("document_versions");
        b.HasKey(x => x.Id);

        b.Property(x => x.StorageKey).IsRequired().HasMaxLength(1024);
        b.Property(x => x.OriginalFileName).HasMaxLength(512);
        b.Property(x => x.Sha256).HasMaxLength(128);

        b.HasIndex(x => new { x.DocumentId, x.VersionNumber }).IsUnique();

        b.Property(x => x.RowVersion).IsConcurrencyToken();
    }
}
