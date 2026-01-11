using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class NotificationMessage
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? UserId { get; set; }

    public short Channel { get; set; }

    public string? TemplateKey { get; set; }

    public string? Subject { get; set; }

    public string Body { get; set; } = null!;

    public string DataJson { get; set; } = null!;

    public short Status { get; set; }

    public DateTime? ScheduledAt { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<NotificationAttempt> NotificationAttempts { get; set; } = new List<NotificationAttempt>();

    public virtual UserProfile? User { get; set; }
}
