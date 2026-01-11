using System;
using System.Collections.Generic;
using System.Net;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class AuditEvent
{
    public Guid Id { get; set; }

    public Guid BankId { get; set; }

    public Guid? ActorUserId { get; set; }

    public string? ActorKeycloakId { get; set; }

    public string Action { get; set; } = null!;

    public string? EntityType { get; set; }

    public Guid? EntityId { get; set; }

    public DateTime OccurredAt { get; set; }

    public IPAddress? Ip { get; set; }

    public string? UserAgent { get; set; }

    public Guid? CorrelationId { get; set; }

    public string DetailsJson { get; set; } = null!;

    public virtual UserProfile? ActorUser { get; set; }

    public virtual Bank Bank { get; set; } = null!;
}
