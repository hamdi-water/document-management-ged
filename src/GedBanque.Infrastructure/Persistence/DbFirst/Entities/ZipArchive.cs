using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ZipArchive
{
    public Guid Id { get; set; }

    public Guid IngestJobId { get; set; }

    public string ArchiveName { get; set; } = null!;

    public string RawStorageKey { get; set; } = null!;

    public int? Entries { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual IngestJob IngestJob { get; set; } = null!;
}
