using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DisposalJob
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RunAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string SummaryJson { get; set; } = null!;

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<DisposalCertificate> DisposalCertificates { get; set; } = new List<DisposalCertificate>();
}
