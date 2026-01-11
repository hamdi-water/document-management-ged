using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentMetadatum
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public string Key { get; set; } = null!;

    public string? ValueText { get; set; }

    public decimal? ValueNumber { get; set; }

    public DateOnly? ValueDate { get; set; }

    public string? ValueJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Document Document { get; set; } = null!;
}
