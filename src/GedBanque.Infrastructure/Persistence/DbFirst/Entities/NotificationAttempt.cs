using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class NotificationAttempt
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public int AttemptNo { get; set; }

    public short Status { get; set; }

    public string? ProviderResponse { get; set; }

    public string? Error { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual NotificationMessage Message { get; set; } = null!;
}
