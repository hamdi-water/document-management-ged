using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LegalHoldItem
{
    public Guid Id { get; set; }

    public Guid LegalHoldId { get; set; }

    public string EntityType { get; set; } = null!;

    public Guid EntityId { get; set; }

    public virtual LegalHold LegalHold { get; set; } = null!;
}
