using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class LoanRequiredDocument
{
    public Guid Id { get; set; }

    public Guid TemplateId { get; set; }

    public short DocumentType { get; set; }

    public bool IsMandatory { get; set; }

    public string RulesJson { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual ICollection<LoanChecklistItem> LoanChecklistItems { get; set; } = new List<LoanChecklistItem>();

    public virtual LoanProductTemplate Template { get; set; } = null!;
}
