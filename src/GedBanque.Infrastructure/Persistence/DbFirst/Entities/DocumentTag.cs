using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentTag
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public string Name { get; set; } = null!;

    public string? Color { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
