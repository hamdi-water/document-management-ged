using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ExtractionField
{
    public Guid Id { get; set; }

    public Guid ExtractionResultId { get; set; }

    public string FieldKey { get; set; } = null!;

    public string? FieldLabel { get; set; }

    public string? ValueText { get; set; }

    public string? ValueJson { get; set; }

    public decimal? Confidence { get; set; }

    public int? PageNumber { get; set; }

    public string? BboxJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ExtractionResult ExtractionResult { get; set; } = null!;
}
