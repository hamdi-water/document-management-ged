using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanCommitteeAgendaItem
{
    public Guid Id { get; set; }

    public Guid MeetingId { get; set; }

    public Guid LoanFileId { get; set; }

    public int SortOrder { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;

    public virtual LoanCommitteeMeeting Meeting { get; set; } = null!;
}
