using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ScanQualityAssessment
{
    public Guid Id { get; set; }

    public Guid DocumentVersionId { get; set; }

    public decimal? BlurScore { get; set; }

    public decimal? AngleDegrees { get; set; }

    public decimal? ContrastScore { get; set; }

    public decimal? OverallScore { get; set; }

    public bool Passed { get; set; }

    public string DetailsJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual DocumentVersion DocumentVersion { get; set; } = null!;
}
