using GedBanque.Domain.Entities.Cases.Core;
using GedBanque.Domain.Entities.Documents.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GedBanque.Infrastructure.Persistence.Configurations.Documents;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> b)
    {
        b.ToTable("documents");
        b.HasKey(x => x.Id);

        b.Property(x => x.FileName).IsRequired().HasMaxLength(512);
        b.Property(x => x.ContentType).IsRequired().HasMaxLength(128);
        b.Property(x => x.Sha256).HasMaxLength(128);

        b.HasIndex(x => x.CaseFileId);

        b.HasOne<CaseFile>()
            .WithMany()
            .HasForeignKey(x => x.CaseFileId)
            .OnDelete(DeleteBehavior.SetNull);

        b.Property(x => x.RowVersion).IsConcurrencyToken();

        b.HasMany(x => x.Versions)
            .WithOne()
            .HasForeignKey(v => v.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
