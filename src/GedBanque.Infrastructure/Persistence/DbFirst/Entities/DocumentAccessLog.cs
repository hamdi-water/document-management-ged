using System;
using System.Collections.Generic;
using System.Net;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentAccessLog
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid? VersionId { get; set; }

    public Guid? UserId { get; set; }

    public short Action { get; set; }

    public DateTime OccurredAt { get; set; }

    public IPAddress? Ip { get; set; }

    public string? UserAgent { get; set; }

    public string DetailsJson { get; set; } = null!;

    public virtual Bank Bank { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;

    public virtual UserProfile? User { get; set; }

    public virtual DocumentVersion? Version { get; set; }
}
