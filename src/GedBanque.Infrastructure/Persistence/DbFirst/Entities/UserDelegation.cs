using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class UserDelegation
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid FromUserId { get; set; }

    public Guid ToUserId { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string Scopes { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual UserProfile FromUser { get; set; } = null!;

    public virtual UserProfile ToUser { get; set; } = null!;
}
