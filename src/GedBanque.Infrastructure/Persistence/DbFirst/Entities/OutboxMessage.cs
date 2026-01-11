using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class OutboxMessage
{
    public Guid Id { get; set; }

    public Guid? BankId { get; set; }

    public string? AggregateType { get; set; }

    public Guid? AggregateId { get; set; }

    public string MessageType { get; set; } = null!;

    public string PayloadJson { get; set; } = null!;

    public string HeadersJson { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public DateTime AvailableAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public short Status { get; set; }

    public string? Error { get; set; }

    public virtual Bank? Bank { get; set; }
}
