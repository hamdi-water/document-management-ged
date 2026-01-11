using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class KycLock
{
    public Guid Id { get; set; }

    public Guid KycProfileId { get; set; }

    public Guid LockedByUserId { get; set; }

    public DateTime LockedAt { get; set; }

    public string? Reason { get; set; }

    public virtual KycProfile KycProfile { get; set; } = null!;

    public virtual UserProfile LockedByUser { get; set; } = null!;
}
