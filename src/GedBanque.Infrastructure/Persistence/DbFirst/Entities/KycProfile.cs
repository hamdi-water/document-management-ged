using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class KycProfile
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid CaseFileId { get; set; }

    public string? CustomerCif { get; set; }

    public string? CustomerCin { get; set; }

    public short RiskLevel { get; set; }

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual CaseFile CaseFile { get; set; } = null!;

    public virtual ICollection<KycAccessLog> KycAccessLogs { get; set; } = new List<KycAccessLog>();

    public virtual ICollection<KycIdentityDocument> KycIdentityDocuments { get; set; } = new List<KycIdentityDocument>();

    public virtual KycLock? KycLock { get; set; }

    public virtual ICollection<KycScreeningHit> KycScreeningHits { get; set; } = new List<KycScreeningHit>();
}
