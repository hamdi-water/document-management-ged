using GedBanque.Domain.Entities.Cases.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GedBanque.Infrastructure.Persistence.Configurations.Cases;

public sealed class CaseFileConfiguration : IEntityTypeConfiguration<CaseFile>
{
    public void Configure(EntityTypeBuilder<CaseFile> b)
    {
        b.ToTable("case_files");
        b.HasKey(x => x.Id);

        b.Property(x => x.CaseNumber).IsRequired().HasMaxLength(64);
        b.HasIndex(x => x.CaseNumber).IsUnique();

        b.Property(x => x.Title).HasMaxLength(256);
        b.Property(x => x.Status).HasMaxLength(64);

        b.Property(x => x.RowVersion).IsConcurrencyToken();
    }
}
