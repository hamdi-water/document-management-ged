using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Security;

namespace GedBanque.Domain.Entities.Security;

public sealed class DocumentAclEntry : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string PrincipalType { get; set; } = "User"; // User/Role/Agency
    public string PrincipalId { get; set; } = string.Empty; // UserId (Guid) or role name
    public AclPermission Permission { get; set; }

    public DateTimeOffset? ValidFrom { get; set; }
    public DateTimeOffset? ValidTo { get; set; }
}

public sealed class CaseAclEntry : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public string PrincipalType { get; set; } = "User";
    public string PrincipalId { get; set; } = string.Empty;
    public AclPermission Permission { get; set; }

    public DateTimeOffset? ValidFrom { get; set; }
    public DateTimeOffset? ValidTo { get; set; }
}

public sealed class ApprovalRequest : AuditableEntity
{
    public string ResourceType { get; set; } = string.Empty; // DOC/LOAN/KYC
    public string ResourceId { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty; // e.g. HARD_DELETE, COMMITTEE_PUBLISH
    public Guid RequestedByUserId { get; set; }

    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    public Guid? DecidedByUserId { get; set; }
    public DateTimeOffset RequestedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DecidedAt { get; set; }

    public string? Reason { get; set; }
}
