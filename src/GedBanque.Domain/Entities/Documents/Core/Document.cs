using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Documents;

namespace GedBanque.Domain.Entities.Documents.Core;

public sealed class Document : AuditableEntity
{
    public Guid? CaseFileId { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long SizeBytes { get; set; }
    public string? Sha256 { get; set; }

    public DocumentStatus Status { get; set; } = DocumentStatus.Active;

    public ICollection<Versions.DocumentVersion> Versions { get; set; } = new List<Versions.DocumentVersion>();
}
