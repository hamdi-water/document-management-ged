using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class IngestItem
{
    public Guid Id { get; set; }

    public Guid IngestJobId { get; set; }

    public string OriginalName { get; set; } = null!;

    public string? MimeType { get; set; }

    public long? Size { get; set; }

    public short Status { get; set; }

    public Guid? DocumentId { get; set; }

    public string ErrorsJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Document? Document { get; set; }

    public virtual IngestJob IngestJob { get; set; } = null!;
}
