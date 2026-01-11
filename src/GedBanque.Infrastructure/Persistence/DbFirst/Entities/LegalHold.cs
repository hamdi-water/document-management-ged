using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LegalHold
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Reason { get; set; } = null!;

    public Guid? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual UserProfile? CreatedByUser { get; set; }

    public virtual ICollection<LegalHoldItem> LegalHoldItems { get; set; } = new List<LegalHoldItem>();
}
