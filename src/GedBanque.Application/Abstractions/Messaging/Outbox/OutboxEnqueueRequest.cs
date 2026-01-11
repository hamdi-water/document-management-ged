namespace GedBanque.Application.Abstractions.Messaging.Outbox;

public sealed record OutboxEnqueueRequest(
    string MessageType,
    string PayloadJson,
    string? HeadersJson = null,
    Guid? BankId = null,
    string? AggregateType = null,
    Guid? AggregateId = null,
    DateTimeOffset? OccurredAt = null,
    DateTimeOffset? AvailableAt = null,
    Guid? CorrelationId = null);
