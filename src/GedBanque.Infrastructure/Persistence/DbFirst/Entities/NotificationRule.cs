using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class NotificationRule
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Key { get; set; } = null!;

    public string RuleJson { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;
}
