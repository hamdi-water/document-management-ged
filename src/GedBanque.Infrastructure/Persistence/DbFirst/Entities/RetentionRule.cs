using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class RetentionRule
{
    public Guid Id { get; set; }

    public Guid PolicyId { get; set; }

    public string AppliesToEntity { get; set; } = null!;

    public string FilterJson { get; set; } = null!;

    public int RetentionDays { get; set; }

    public string? EventTrigger { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual RetentionPolicy Policy { get; set; } = null!;
}
