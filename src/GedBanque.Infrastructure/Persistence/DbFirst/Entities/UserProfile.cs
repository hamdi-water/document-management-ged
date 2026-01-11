using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class UserProfile
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? AgencyId { get; set; }

    public Guid? BranchId { get; set; }

    public string KeycloakUserId { get; set; } = null!;

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Cin { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Locale { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Agency? Agency { get; set; }

    public virtual ICollection<ApprovalRequest> ApprovalRequestApprovedByUsers { get; set; } = new List<ApprovalRequest>();

    public virtual ICollection<ApprovalRequest> ApprovalRequestRequestedByUsers { get; set; } = new List<ApprovalRequest>();

    public virtual ICollection<AuditEvent> AuditEvents { get; set; } = new List<AuditEvent>();

    public virtual Bank Bank { get; set; } = null!;

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<CaseFile> CaseFiles { get; set; } = new List<CaseFile>();

    public virtual ICollection<CaseTimelineEvent> CaseTimelineEvents { get; set; } = new List<CaseTimelineEvent>();

    public virtual ICollection<DocumentAccessLog> DocumentAccessLogs { get; set; } = new List<DocumentAccessLog>();

    public virtual ICollection<DocumentCheckout> DocumentCheckouts { get; set; } = new List<DocumentCheckout>();

    public virtual ICollection<DocumentShareLink> DocumentShareLinks { get; set; } = new List<DocumentShareLink>();

    public virtual ICollection<DocumentVersion> DocumentVersions { get; set; } = new List<DocumentVersion>();

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<IngestJob> IngestJobs { get; set; } = new List<IngestJob>();

    public virtual ICollection<KycAccessLog> KycAccessLogs { get; set; } = new List<KycAccessLog>();

    public virtual ICollection<KycLock> KycLocks { get; set; } = new List<KycLock>();

    public virtual ICollection<KycScreeningHit> KycScreeningHits { get; set; } = new List<KycScreeningHit>();

    public virtual ICollection<LegalHold> LegalHolds { get; set; } = new List<LegalHold>();

    public virtual ICollection<LoanCommitteeDecision> LoanCommitteeDecisions { get; set; } = new List<LoanCommitteeDecision>();

    public virtual ICollection<LoanWorkflowStep> LoanWorkflowSteps { get; set; } = new List<LoanWorkflowStep>();

    public virtual ICollection<NotificationDigest> NotificationDigests { get; set; } = new List<NotificationDigest>();

    public virtual ICollection<NotificationMessage> NotificationMessages { get; set; } = new List<NotificationMessage>();

    public virtual ICollection<NotificationPreference> NotificationPreferences { get; set; } = new List<NotificationPreference>();

    public virtual ICollection<ScanSession> ScanSessions { get; set; } = new List<ScanSession>();

    public virtual ICollection<UserDelegation> UserDelegationFromUsers { get; set; } = new List<UserDelegation>();

    public virtual ICollection<UserDelegation> UserDelegationToUsers { get; set; } = new List<UserDelegation>();
}
