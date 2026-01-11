using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ESignatureRequest
{
    public Guid Id { get; set; }

    public Guid LoanFileId { get; set; }

    public string? Provider { get; set; }

    public string? ExternalId { get; set; }

    public short Status { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string PayloadJson { get; set; } = null!;

    public virtual LoanFile LoanFile { get; set; } = null!;
}
