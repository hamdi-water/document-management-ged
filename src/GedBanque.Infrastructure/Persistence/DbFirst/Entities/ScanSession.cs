using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ScanSession
{
    public Guid Id { get; set; }

    public Guid IngestJobId { get; set; }

    public string? DeviceId { get; set; }

    public string? DeviceType { get; set; }

    public Guid? OperatorUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual IngestJob IngestJob { get; set; } = null!;

    public virtual UserProfile? OperatorUser { get; set; }
}
