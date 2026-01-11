using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanGuarantee
{
    public Guid Id { get; set; }

    public Guid LoanFileId { get; set; }

    public short Type { get; set; }

    public string DetailsJson { get; set; } = null!;

    public DateOnly? DueDate { get; set; }

    public DateOnly? ReleasedAt { get; set; }

    public virtual LoanFile LoanFile { get; set; } = null!;
}
