using GedBanque.Domain.Common;
using GedBanque.Domain.Enums.Loans;

namespace GedBanque.Domain.Entities.Loans;

public sealed class LoanProductTemplate : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // unique
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SlaDays { get; set; } = 10;

    public string? RequiredDocsJson { get; set; } // jsonb (later: normalize)
}

public sealed class LoanFile : AuditableEntity
{
    public Guid CaseFileId { get; set; }              // one-to-one
    public Guid ProductTemplateId { get; set; }

    public LoanStatus Status { get; set; } = LoanStatus.Draft;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TND";
    public int TermMonths { get; set; }
    public decimal? InterestRate { get; set; }
}

public sealed class LoanChecklistItem : AuditableEntity
{
    public Guid LoanFileId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;

    public bool IsRequired { get; set; } = true;
    public bool IsSatisfied { get; set; }

    public Guid? RelatedDocumentId { get; set; } // GED Document
}

public sealed class LoanCommitteeMeeting : AuditableEntity
{
    public DateTimeOffset ScheduledAt { get; set; }
    public string? Location { get; set; }
    public string Status { get; set; } = "Planned"; // Planned/Done/Cancelled

    public Guid? MinutesDocumentId { get; set; } // GED Document for PV comitÃ©
}

public sealed class LoanCommitteeDecision : AuditableEntity
{
    public Guid LoanFileId { get; set; }
    public Guid? MeetingId { get; set; }

    public CommitteeDecisionType Decision { get; set; }
    public string? Motif { get; set; }

    public DateTimeOffset DecidedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? DecidedByUserId { get; set; }
}
