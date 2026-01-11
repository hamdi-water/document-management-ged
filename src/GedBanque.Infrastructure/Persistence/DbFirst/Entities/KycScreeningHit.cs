using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class KycScreeningHit
{
    public Guid Id { get; set; }

    public Guid KycProfileId { get; set; }

    public string? Source { get; set; }

    public decimal? HitScore { get; set; }

    public string? MatchedName { get; set; }

    public string DetailsJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public Guid? ResolvedByUserId { get; set; }

    public virtual KycProfile KycProfile { get; set; } = null!;

    public virtual UserProfile? ResolvedByUser { get; set; }
}
