using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentPreview
{
    public Guid Id { get; set; }

    public Guid DocumentVersionId { get; set; }

    public int Pages { get; set; }

    public short PreviewStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<DocumentPreviewPage> DocumentPreviewPages { get; set; } = new List<DocumentPreviewPage>();

    public virtual DocumentVersion DocumentVersion { get; set; } = null!;
}
