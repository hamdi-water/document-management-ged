using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class Bank
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Agency> Agencies { get; set; } = new List<Agency>();

    public virtual ICollection<ApprovalRequest> ApprovalRequests { get; set; } = new List<ApprovalRequest>();

    public virtual ICollection<AuditEvent> AuditEvents { get; set; } = new List<AuditEvent>();

    public virtual ICollection<CaseFile> CaseFiles { get; set; } = new List<CaseFile>();

    public virtual ICollection<DisposalJob> DisposalJobs { get; set; } = new List<DisposalJob>();

    public virtual ICollection<DocumentAccessLog> DocumentAccessLogs { get; set; } = new List<DocumentAccessLog>();

    public virtual ICollection<DocumentTag> DocumentTags { get; set; } = new List<DocumentTag>();

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<IndexingJob> IndexingJobs { get; set; } = new List<IndexingJob>();

    public virtual ICollection<IngestJob> IngestJobs { get; set; } = new List<IngestJob>();

    public virtual ICollection<KycProfile> KycProfiles { get; set; } = new List<KycProfile>();

    public virtual ICollection<LegalHold> LegalHolds { get; set; } = new List<LegalHold>();

    public virtual ICollection<LoanCommitteeMeeting> LoanCommitteeMeetings { get; set; } = new List<LoanCommitteeMeeting>();

    public virtual ICollection<LoanFile> LoanFiles { get; set; } = new List<LoanFile>();

    public virtual ICollection<LoanProductTemplate> LoanProductTemplates { get; set; } = new List<LoanProductTemplate>();

    public virtual ICollection<NotificationDigest> NotificationDigests { get; set; } = new List<NotificationDigest>();

    public virtual ICollection<NotificationMessage> NotificationMessages { get; set; } = new List<NotificationMessage>();

    public virtual ICollection<NotificationRule> NotificationRules { get; set; } = new List<NotificationRule>();

    public virtual ICollection<NotificationTemplate> NotificationTemplates { get; set; } = new List<NotificationTemplate>();

    public virtual ICollection<OutboxMessage> OutboxMessages { get; set; } = new List<OutboxMessage>();

    public virtual ICollection<RecordState> RecordStates { get; set; } = new List<RecordState>();

    public virtual ICollection<RetentionPolicy> RetentionPolicies { get; set; } = new List<RetentionPolicy>();

    public virtual ICollection<UserDelegation> UserDelegations { get; set; } = new List<UserDelegation>();

    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
}
