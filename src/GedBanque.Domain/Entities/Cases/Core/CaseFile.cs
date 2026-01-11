using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Workflows;

namespace GedBanque.Domain.Entities.Cases.Core;

public sealed class CaseFile : AuditableEntity
{
    public string CaseNumber { get; set; } = string.Empty;
    public CaseType CaseType { get; set; }

    public string? Title { get; set; }
    public string? Status { get; set; }
}
