using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class KycIdentityDocument
{
    public Guid Id { get; set; }

    public Guid KycProfileId { get; set; }

    public short DocType { get; set; }

    public string? Number { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public Guid? DocumentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Document? Document { get; set; }

    public virtual KycProfile KycProfile { get; set; } = null!;
}
