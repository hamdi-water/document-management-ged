using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanContractPacket
{
    public Guid Id { get; set; }

    public Guid LoanFileId { get; set; }

    public short Status { get; set; }

    public DateTime? GeneratedAt { get; set; }

    public Guid? DocumentId { get; set; }

    public virtual Document? Document { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;
}
