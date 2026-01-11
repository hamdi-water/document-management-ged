using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class NotificationTemplate
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Key { get; set; } = null!;

    public short Channel { get; set; }

    public string Locale { get; set; } = null!;

    public string? Subject { get; set; }

    public string Body { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;
}
