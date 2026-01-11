using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentCheckout
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public Guid CheckedOutByUserId { get; set; }

    public DateTime CheckedOutAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public virtual UserProfile CheckedOutByUser { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;
}
