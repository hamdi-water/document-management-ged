using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class CaseTimelineEvent
{
    public Guid Id { get; set; }

    public Guid CaseFileId { get; set; }

    public string EventType { get; set; } = null!;

    public string? Message { get; set; }

    public string DataJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public virtual CaseFile CaseFile { get; set; } = null!;

    public virtual UserProfile? CreatedByUser { get; set; }
}
