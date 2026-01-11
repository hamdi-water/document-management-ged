using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentShareLink
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime? ExpiresAt { get; set; }

    public int? MaxDownloads { get; set; }

    public int Downloads { get; set; }

    public string? WatermarkText { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public virtual UserProfile? CreatedByUser { get; set; }

    public virtual Document Document { get; set; } = null!;
}
