using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Notifications;

namespace GedBanque.Domain.Entities.Notifications;

public sealed class NotificationTemplate : AuditableEntity
{
    public string Code { get; set; } = string.Empty;     // unique
    public NotificationChannel Channel { get; set; }
    public string Language { get; set; } = "fr";         // fr/ar/en
    public string? Subject { get; set; }
    public string Body { get; set; } = string.Empty;
}

public sealed class NotificationPreference : AuditableEntity
{
    public Guid UserId { get; set; } // UserProfile.Id
    public NotificationChannel Channel { get; set; }
    public bool Enabled { get; set; } = true;
}

public sealed class NotificationMessage : AuditableEntity
{
    public Guid TemplateId { get; set; }
    public NotificationChannel Channel { get; set; }

    public Guid? RecipientUserId { get; set; }
    public Guid? RecipientCustomerId { get; set; }

    public string PayloadJson { get; set; } = "{}"; // jsonb
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
}

public sealed class NotificationAttempt : AuditableEntity
{
    public Guid MessageId { get; set; }
    public int AttemptNo { get; set; }

    public bool Success { get; set; }
    public string? Error { get; set; }

    public DateTimeOffset AttemptedAt { get; set; } = DateTimeOffset.UtcNow;
}
