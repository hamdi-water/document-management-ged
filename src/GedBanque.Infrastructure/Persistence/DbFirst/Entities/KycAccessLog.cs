using System;
using System.Collections.Generic;
using System.Net;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class KycAccessLog
{
    public Guid Id { get; set; }

    public Guid KycProfileId { get; set; }

    public Guid? UserId { get; set; }

    public string? Purpose { get; set; }

    public DateTime OccurredAt { get; set; }

    public IPAddress? Ip { get; set; }

    public string? UserAgent { get; set; }

    public virtual KycProfile KycProfile { get; set; } = null!;

    public virtual UserProfile? User { get; set; }
}
