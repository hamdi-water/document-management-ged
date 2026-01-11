using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class OcrResult
{
    public Guid Id { get; set; }

    public Guid DocumentVersionId { get; set; }

    public string? Language { get; set; }

    public string? Engine { get; set; }

    public string? TextContent { get; set; }

    public decimal? Confidence { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual DocumentVersion DocumentVersion { get; set; } = null!;
}
