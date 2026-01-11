using GedBanque.Domain.Common;
using GedBanque.Domain.Enums;

namespace GedBanque.Domain.Entities;

/* ---------------- TENANCY ---------------- */
public sealed class Bank : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class Agency : AuditableEntity
{
    public Guid BankId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class Branch : AuditableEntity
{
    public Guid AgencyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class OrganizationUnit : AuditableEntity
{
    public Guid BankId { get; set; }
    public Guid? ParentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Unit";
}

/* ---------------- USERS / SECURITY ---------------- */
public sealed class UserProfile : AuditableEntity
{
    public string KeycloakSub { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }

    // Tunisian CIN
    public string? Cin { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public Guid? BankId { get; set; }
    public Guid? AgencyId { get; set; }
    public Guid? BranchId { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class Role : AuditableEntity
{
    public Guid BankId { get; set; }
    public string Code { get; set; } = string.Empty; // e.g. LOAN_OFFICER
    public string Name { get; set; } = string.Empty;
    public bool IsSystem { get; set; } = false;
}

public sealed class Permission : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // e.g. DOC_VIEW
    public string? Description { get; set; }
}

public sealed class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}

public sealed class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public sealed class ResourceAclEntry : AuditableEntity
{
    public Guid BankId { get; set; }
    public string ResourceType { get; set; } = "Document"; // Document/CaseFile/Kyc/Loan
    public Guid ResourceId { get; set; }

    public string PrincipalType { get; set; } = "User"; // User/Role
    public Guid PrincipalId { get; set; }

    public string PermissionsJson { get; set; } = "[]";
    public DateTimeOffset? ExpiresAt { get; set; }
}

public sealed class Delegation : AuditableEntity
{
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string ScopesJson { get; set; } = "[]";
}

public sealed class ApprovalRequest : AuditableEntity
{
    public string Type { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;

    public Guid RequestedByUserId { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    public Guid? DecidedByUserId { get; set; }
    public DateTimeOffset RequestedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DecidedAt { get; set; }

    public string? Reason { get; set; }
}

public sealed class DistributedLock : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset AcquiredAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
    public string Owner { get; set; } = string.Empty;
}

/* ---------------- CASE MANAGEMENT ---------------- */
public sealed class CaseFile : AuditableEntity
{
    public Guid BankId { get; set; }
    public Guid? AgencyId { get; set; }
    public Guid? OwnerUserId { get; set; }

    public string CaseNumber { get; set; } = string.Empty;
    public CaseType CaseType { get; set; }

    public string? Title { get; set; }
    public string? Status { get; set; }
}

public sealed class CaseTimelineEvent : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public DateTimeOffset OccurredOn { get; set; } = DateTimeOffset.UtcNow;
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? ActorUserId { get; set; }
}

public sealed class CaseDocumentLink
{
    public Guid CaseFileId { get; set; }
    public Guid DocumentId { get; set; }
}

/* ---------------- DOCUMENTS (GED) ---------------- */
public sealed class Document : AuditableEntity
{
    public Guid BankId { get; set; }
    public Guid? AgencyId { get; set; }
    public Guid? CaseFileId { get; set; }

    public string DocumentType { get; set; } = "Generic";
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long SizeBytes { get; set; }
    public string? Sha256 { get; set; }

    public DocumentStatus Status { get; set; } = DocumentStatus.Active;

    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();
}

public sealed class DocumentVersion : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public int VersionNumber { get; set; }

    public string StorageKey { get; set; } = string.Empty;
    public string? OriginalFileName { get; set; }
    public long SizeBytes { get; set; }
    public string? Sha256 { get; set; }
}

public sealed class DocumentTag : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Tag { get; set; } = string.Empty;
}

public sealed class DocumentMetadata : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class DocumentAccessLog : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public Guid? UserId { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Action { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public sealed class DocumentShareLink : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public string PermissionsJson { get; set; } = "{}";
    public string? WatermarkText { get; set; }
}

public sealed class DocumentPreview : AuditableEntity
{
    public Guid DocumentVersionId { get; set; }
    public int PageCount { get; set; }
    public string? ThumbnailKey { get; set; }
    public string? PreviewKey { get; set; }
}

public sealed class DocumentOcrResult : AuditableEntity
{
    public Guid DocumentVersionId { get; set; }
    public string Language { get; set; } = "fr";
    public double QualityScore { get; set; }
    public string Text { get; set; } = string.Empty;
    public string DataJson { get; set; } = "{}";
}

public sealed class DocumentExtractedField : AuditableEntity
{
    public Guid DocumentVersionId { get; set; }
    public string FieldType { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public double Confidence { get; set; }
}

public sealed class DocumentCheckout : AuditableEntity
{
    public Guid DocumentId { get; set; }
    public Guid CheckedOutByUserId { get; set; }
    public DateTimeOffset CheckedOutAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
}

/* ---------------- KYC ---------------- */
public sealed class KycProfile : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public string CustomerType { get; set; } = "Individual";
    public string? Cif { get; set; }

    public string? Cin { get; set; }

    public string? FullName { get; set; }
    public DateOnly? DateOfBirth { get; set; }

    public string RiskLevel { get; set; } = "Medium";
    public KycStatus Status { get; set; } = KycStatus.Draft;
}

public sealed class KycDocumentLink : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public Guid DocumentId { get; set; }
    public string Kind { get; set; } = "Identity";
}

public sealed class KycLock : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public Guid LockedByUserId { get; set; }
    public DateTimeOffset LockedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReleasedAt { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public sealed class KycAccessLog : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string Action { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public sealed class KycScreeningHit : AuditableEntity
{
    public Guid KycProfileId { get; set; }
    public string Provider { get; set; } = "none";
    public double MatchScore { get; set; }
    public string DataJson { get; set; } = "{}";
    public string Status { get; set; } = "Open";
}

/* ---------------- LOANS ---------------- */
public sealed class LoanProductTemplate : AuditableEntity
{
    public Guid BankId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public string RequiredDocsJson { get; set; } = "[]";
    public string StepsJson { get; set; } = "[]";
    public int SlaDays { get; set; } = 10;
}

public sealed class LoanFile : AuditableEntity
{
    public Guid CaseFileId { get; set; }
    public Guid LoanProductTemplateId { get; set; }

    public string? Cif { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TND";

    public LoanStatus Status { get; set; } = LoanStatus.Draft;
    public DateTimeOffset? SubmittedAt { get; set; }
}

public sealed class LoanChecklistItem : AuditableEntity
{
    public Guid LoanFileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; } = true;
    public bool IsCompleted { get; set; }
    public DateTimeOffset? DueDate { get; set; }
}

public sealed class LoanCommitteeMeeting : AuditableEntity
{
    public Guid BankId { get; set; }
    public Guid? AgencyId { get; set; }
    public DateTimeOffset ScheduledAt { get; set; }
    public string Status { get; set; } = "Planned";
}

public sealed class LoanCommitteeItem : AuditableEntity
{
    public Guid LoanCommitteeMeetingId { get; set; }
    public Guid LoanFileId { get; set; }
    public string Decision { get; set; } = "Pending";
    public string? Notes { get; set; }
}

public sealed class LoanGuarantee : AuditableEntity
{
    public Guid LoanFileId { get; set; }
    public string Type { get; set; } = "Mortgage";
    public string DetailsJson { get; set; } = "{}";
    public DateTimeOffset? DueDate { get; set; }
}

public sealed class LoanContract : AuditableEntity
{
    public Guid LoanFileId { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTimeOffset? GeneratedAt { get; set; }
    public DateTimeOffset? SignedAt { get; set; }
    public string? StorageKey { get; set; }
}

/* ---------------- NOTIFICATIONS ---------------- */
public sealed class NotificationTemplate : AuditableEntity
{
    public string Key { get; set; } = string.Empty;
    public string Language { get; set; } = "fr";
    public string Channel { get; set; } = "Email";
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}

public sealed class NotificationPreference : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Channel { get; set; } = "Email";
    public bool IsEnabled { get; set; } = true;
}

public sealed class Notification : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Channel { get; set; } = "Email";
    public string TemplateKey { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
}

public sealed class NotificationAttempt : AuditableEntity
{
    public Guid NotificationId { get; set; }
    public int AttemptNo { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Error { get; set; }
    public DateTimeOffset? NextRetryOn { get; set; }
}

/* ---------------- RETENTION ---------------- */
public sealed class RetentionPolicy : AuditableEntity
{
    public Guid BankId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class RetentionRule : AuditableEntity
{
    public Guid RetentionPolicyId { get; set; }
    public string DocumentType { get; set; } = "Generic";
    public int RetentionDays { get; set; } = 365;
    public string TriggerEvent { get; set; } = "Created";
    public RetentionLifecycle TargetState { get; set; } = RetentionLifecycle.Archived;
}

public sealed class LegalHold : AuditableEntity
{
    public Guid? CaseFileId { get; set; }
    public Guid? DocumentId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid CreatedByUserId { get; set; }
    public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReleasedOn { get; set; }
}

public sealed class DisposalJob : AuditableEntity
{
    public Guid BankId { get; set; }
    public DateTimeOffset ScheduledAt { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "Planned";
}

public sealed class DisposalItem : AuditableEntity
{
    public Guid DisposalJobId { get; set; }
    public Guid DocumentId { get; set; }
    public string Status { get; set; } = "Pending";
}

public sealed class DisposalCertificate : AuditableEntity
{
    public Guid DisposalJobId { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string Sha256 { get; set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; set; } = DateTimeOffset.UtcNow;
}

/* ---------------- AUDIT ---------------- */
public sealed class AuditEvent : AuditableEntity
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;

    public Guid? UserId { get; set; }
    public string ActorId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;

    public string? Reason { get; set; }
    public string? MetadataJson { get; set; }
}
