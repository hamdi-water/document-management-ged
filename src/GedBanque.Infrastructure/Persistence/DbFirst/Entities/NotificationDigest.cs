using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class NotificationDigest
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? UserId { get; set; }

    public short Period { get; set; }

    public string Locale { get; set; } = null!;

    public short Status { get; set; }

    public DateTime WindowStart { get; set; }

    public DateTime WindowEnd { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? SentAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual UserProfile? User { get; set; }
}
