using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class IngestJob
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public short SourceType { get; set; }

    public short Status { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public string DataJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual UserProfile? CreatedByUser { get; set; }

    public virtual ICollection<EmailMessage> EmailMessages { get; set; } = new List<EmailMessage>();

    public virtual ICollection<IngestItem> IngestItems { get; set; } = new List<IngestItem>();

    public virtual ICollection<ScanSession> ScanSessions { get; set; } = new List<ScanSession>();

    public virtual ICollection<ZipArchive> ZipArchives { get; set; } = new List<ZipArchive>();
}
