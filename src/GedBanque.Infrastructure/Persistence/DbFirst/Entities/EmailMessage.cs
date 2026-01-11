using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class EmailMessage
{
    public Guid Id { get; set; }

    public Guid IngestJobId { get; set; }

    public string? MessageId { get; set; }

    public string? FromAddress { get; set; }

    public string? ToAddresses { get; set; }

    public string? Subject { get; set; }

    public DateTime? ReceivedAt { get; set; }

    public string? RawStorageKey { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual IngestJob IngestJob { get; set; } = null!;
}
