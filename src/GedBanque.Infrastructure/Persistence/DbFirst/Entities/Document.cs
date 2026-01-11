using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class Document
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? CaseFileId { get; set; }

    public short DocumentType { get; set; }

    public string? Title { get; set; }

    public short Status { get; set; }

    public Guid? OwnerUserId { get; set; }

    public short ConfidentialityLevel { get; set; }

    public Guid? CurrentVersionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual CaseFile? CaseFile { get; set; }

    public virtual DocumentVersion? CurrentVersion { get; set; }

    public virtual ICollection<DisposalCertificate> DisposalCertificates { get; set; } = new List<DisposalCertificate>();

    public virtual ICollection<DocumentAccessLog> DocumentAccessLogs { get; set; } = new List<DocumentAccessLog>();

    public virtual DocumentCheckout? DocumentCheckout { get; set; }

    public virtual DocumentIndexEntry? DocumentIndexEntry { get; set; }

    public virtual ICollection<DocumentMetadatum> DocumentMetadata { get; set; } = new List<DocumentMetadatum>();

    public virtual ICollection<DocumentShareLink> DocumentShareLinks { get; set; } = new List<DocumentShareLink>();

    public virtual ICollection<DocumentVersion> DocumentVersions { get; set; } = new List<DocumentVersion>();

    public virtual ICollection<IngestItem> IngestItems { get; set; } = new List<IngestItem>();

    public virtual ICollection<KycIdentityDocument> KycIdentityDocuments { get; set; } = new List<KycIdentityDocument>();

    public virtual ICollection<LoanCommitteeDecision> LoanCommitteeDecisions { get; set; } = new List<LoanCommitteeDecision>();

    public virtual ICollection<LoanContractPacket> LoanContractPackets { get; set; } = new List<LoanContractPacket>();

    public virtual UserProfile? OwnerUser { get; set; }

    public virtual ICollection<DocumentTag> Tags { get; set; } = new List<DocumentTag>();
}
