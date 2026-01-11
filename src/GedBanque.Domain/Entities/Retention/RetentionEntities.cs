using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Retention;

namespace GedBanque.Domain.Entities.Retention;

public sealed class RetentionPolicy : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // unique
    public string Name { get; set; } = string.Empty;

    public string? AppliesToDocumentType { get; set; } // e.g. CIN, CONTRACT
    public int RetentionDays { get; set; } = 3650;     // 10 years default
}

public sealed class LegalHold : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // unique
    public string Reason { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndsAt { get; set; }
}

public sealed class RetentionItem : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public Guid PolicyId { get; set; }
    public Guid? LegalHoldId { get; set; }

    public RetentionState State { get; set; } = RetentionState.Active;

    public DateTimeOffset? EligibleForDisposalAt { get; set; }
    public DateTimeOffset? DisposedAt { get; set; }
}

public sealed class DisposalCertificate : AuditableEntity
{
    public Guid RetentionItemId { get; set; }
    public Guid CertificateDocumentId { get; set; } // GED document (PDF PV destruction)
    public string? CertificateHash { get; set; }
    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
}
