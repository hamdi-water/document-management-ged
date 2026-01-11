using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class RecordState
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string EntityType { get; set; } = null!;

    public Guid EntityId { get; set; }

    public short State { get; set; }

    public DateTime StateChangedAt { get; set; }

    public Guid? PolicyId { get; set; }

    public DateTime? NextActionAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual RetentionPolicy? Policy { get; set; }
}
