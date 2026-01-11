using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanChecklistItem
{
    public Guid Id { get; set; }

    public Guid LoanFileId { get; set; }

    public Guid? RequirementId { get; set; }

    public short Status { get; set; }

    public string? Notes { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;

    public virtual LoanRequiredDocument? Requirement { get; set; }
}
