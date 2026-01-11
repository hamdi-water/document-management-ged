using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanFile
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid CaseFileId { get; set; }

    public Guid? TemplateId { get; set; }

    public string? CustomerCif { get; set; }

    public decimal? Amount { get; set; }

    public string? Currency { get; set; }

    public short Status { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual CaseFile CaseFile { get; set; } = null!;

    public virtual ICollection<ESignatureRequest> ESignatureRequests { get; set; } = new List<ESignatureRequest>();

    public virtual ICollection<LoanChecklistItem> LoanChecklistItems { get; set; } = new List<LoanChecklistItem>();

    public virtual ICollection<LoanCommitteeAgendaItem> LoanCommitteeAgendaItems { get; set; } = new List<LoanCommitteeAgendaItem>();

    public virtual ICollection<LoanCommitteeDecision> LoanCommitteeDecisions { get; set; } = new List<LoanCommitteeDecision>();

    public virtual ICollection<LoanContractPacket> LoanContractPackets { get; set; } = new List<LoanContractPacket>();

    public virtual ICollection<LoanGuarantee> LoanGuarantees { get; set; } = new List<LoanGuarantee>();

    public virtual ICollection<LoanWorkflowStep> LoanWorkflowSteps { get; set; } = new List<LoanWorkflowStep>();

    public virtual LoanProductTemplate? Template { get; set; }
}
