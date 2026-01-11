using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanCommitteeMeeting
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public DateOnly MeetingDate { get; set; }

    public string? Title { get; set; }

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<LoanCommitteeAgendaItem> LoanCommitteeAgendaItems { get; set; } = new List<LoanCommitteeAgendaItem>();

    public virtual ICollection<LoanCommitteeDecision> LoanCommitteeDecisions { get; set; } = new List<LoanCommitteeDecision>();
}
