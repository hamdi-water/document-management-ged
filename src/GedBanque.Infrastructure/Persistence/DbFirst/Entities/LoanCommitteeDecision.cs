using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanCommitteeDecision
{
    public Guid Id { get; set; }

    public Guid MeetingId { get; set; }

    public Guid LoanFileId { get; set; }

    public short Decision { get; set; }

    public string? Reasons { get; set; }

    public Guid? DecidedByUserId { get; set; }

    public DateTime DecidedAt { get; set; }

    public Guid? MinutesDocumentId { get; set; }

    public virtual UserProfile? DecidedByUser { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;

    public virtual LoanCommitteeMeeting Meeting { get; set; } = null!;

    public virtual Document? MinutesDocument { get; set; }
}
