using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DisposalCertificate
{
    public Guid Id { get; set; }

    public Guid DisposalJobId { get; set; }

    public string CertificateNo { get; set; } = null!;

    public Guid? PdfDocumentId { get; set; }

    public string? Sha256 { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual DisposalJob DisposalJob { get; set; } = null!;

    public virtual Document? PdfDocument { get; set; }
}
