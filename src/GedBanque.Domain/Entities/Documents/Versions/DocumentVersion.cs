using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Documents.Versions;

public sealed class DocumentVersion : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public int VersionNumber { get; set; }

    public string StorageKey { get; set; } = string.Empty;
    public string? OriginalFileName { get; set; }
    public long SizeBytes { get; set; }
    public string? Sha256 { get; set; }
}
