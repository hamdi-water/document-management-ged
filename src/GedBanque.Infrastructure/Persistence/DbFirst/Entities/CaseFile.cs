using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class CaseFile
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? AgencyId { get; set; }

    public Guid? BranchId { get; set; }

    public short CaseType { get; set; }

    public string? Reference { get; set; }

    public string? Title { get; set; }

    public string? CustomerCif { get; set; }

    public string? CustomerCin { get; set; }

    public short Status { get; set; }

    public Guid? OwnerUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public virtual Agency? Agency { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<CaseTimelineEvent> CaseTimelineEvents { get; set; } = new List<CaseTimelineEvent>();

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual KycProfile? KycProfile { get; set; }

    public virtual LoanFile? LoanFile { get; set; }

    public virtual UserProfile? OwnerUser { get; set; }
}
