using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Audit.Core;

public sealed class AuditEvent : AuditableEntity
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;

    public string ActorId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;

    public string? Reason { get; set; }
    public string? MetadataJson { get; set; }
}
