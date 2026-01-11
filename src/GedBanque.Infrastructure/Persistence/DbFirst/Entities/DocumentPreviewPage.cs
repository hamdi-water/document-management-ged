using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentPreviewPage
{
    public Guid Id { get; set; }

    public Guid DocumentPreviewId { get; set; }

    public int PageNumber { get; set; }

    public string StorageKey { get; set; } = null!;

    public int? Width { get; set; }

    public int? Height { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual DocumentPreview DocumentPreview { get; set; } = null!;
}
