using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanWorkflowStep
{
    public Guid Id { get; set; }

    public Guid LoanFileId { get; set; }

    public string StepKey { get; set; } = null!;

    public short Status { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public string DataJson { get; set; } = null!;

    public virtual UserProfile? AssignedToUser { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;
}
