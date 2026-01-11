using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Kyc;

namespace GedBanque.Domain.Entities.Kyc;

public sealed class KycProfile : AuditableEntity
{
    public Guid CustomerId { get; set; } // unique per customer
    public string Status { get; set; } = "Draft"; // Draft/Locked/Approved
    public string? RiskLevel { get; set; }        // Low/Med/High
    public DateTimeOffset? LastReviewAt { get; set; }
}

public sealed class KycIdentityDocument : AuditableEntity
{
    public Guid KycProfileId { get; set; }

    public IdentityDocumentType DocType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty; // CIN number when DocType=CinCard
    public DateOnly? IssuedOn { get; set; }
    public DateOnly? ExpiresOn { get; set; }

    public Guid? DocumentId { get; set; } // link to GED Document (scan)
}

public sealed class KycLock : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public bool IsLocked { get; set; }
    public string? Reason { get; set; }
    public Guid? LockedByUserId { get; set; }
    public DateTimeOffset LockedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class KycAccessLog : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public Guid? ActorUserId { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Action { get; set; } = string.Empty; // VIEW/UPDATE
    public string? Reason { get; set; }
}
