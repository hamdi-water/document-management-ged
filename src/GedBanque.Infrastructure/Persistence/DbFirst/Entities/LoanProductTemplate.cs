using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanProductTemplate
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? SlaDays { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<LoanFile> LoanFiles { get; set; } = new List<LoanFile>();

    public virtual ICollection<LoanRequiredDocument> LoanRequiredDocuments { get; set; } = new List<LoanRequiredDocument>();
}
