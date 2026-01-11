using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Documents;

public sealed class DocumentTag : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Tag { get; set; } = string.Empty;
}

public sealed class DocumentMetadataItem : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class DocumentShareLink : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Token { get; set; } = string.Empty; // unique
    public DateTimeOffset ExpiresAt { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public string Permissions { get; set; } = "read"; // simple for MVP
}

public sealed class DocumentAccessLog : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public int? VersionNumber { get; set; }
    public Guid? ActorUserId { get; set; }

    public string Action { get; set; } = string.Empty; // VIEW/DOWNLOAD/UPDATE
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string? Reason { get; set; }
}
