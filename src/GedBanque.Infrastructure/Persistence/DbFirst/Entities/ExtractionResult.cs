using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ExtractionResult
{
    public Guid Id { get; set; }

    public Guid DocumentVersionId { get; set; }

    public string? ExtractorVersion { get; set; }

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual DocumentVersion DocumentVersion { get; set; } = null!;

    public virtual ICollection<ExtractionField> ExtractionFields { get; set; } = new List<ExtractionField>();
}
