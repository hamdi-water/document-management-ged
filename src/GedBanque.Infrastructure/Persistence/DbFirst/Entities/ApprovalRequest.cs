using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class ApprovalRequest
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid RequestedByUserId { get; set; }

    public Guid? ApprovedByUserId { get; set; }

    public string Type { get; set; } = null!;

    public string ResourceType { get; set; } = null!;

    public Guid? ResourceId { get; set; }

    public short Status { get; set; }

    public string? Reason { get; set; }

    public string PayloadJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? DecidedAt { get; set; }

    public virtual UserProfile? ApprovedByUser { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual UserProfile RequestedByUser { get; set; } = null!;
}
