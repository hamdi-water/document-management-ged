using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Cases;

public sealed class CaseTimelineEvent : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;

    public string Type { get; set; } = string.Empty;     // e.g. STATUS_CHANGED, DOC_ADDED
    public string Message { get; set; } = string.Empty;

    public Guid? ActorUserId { get; set; }               // UserProfile.Id (optional)
    public string? MetadataJson { get; set; }            // jsonb
}

public sealed class CaseLink : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public string LinkType { get; set; } = string.Empty; // e.g. RELATED_CASE, LOAN_PARENT
    public Guid LinkedCaseFileId { get; set; }
}
