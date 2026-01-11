using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class RetentionPolicy
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<RecordState> RecordStates { get; set; } = new List<RecordState>();

    public virtual ICollection<RetentionRule> RetentionRules { get; set; } = new List<RetentionRule>();
}
