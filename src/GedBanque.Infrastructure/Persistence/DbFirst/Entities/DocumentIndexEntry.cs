using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentIndexEntry
{
    public Guid DocumentId { get; set; }

    public Guid? VersionId { get; set; }

    public DateTime? IndexedAt { get; set; }

    public short IndexStatus { get; set; }

    public string? OpensearchId { get; set; }

    public string? ContentHash { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual DocumentVersion? Version { get; set; }
}
