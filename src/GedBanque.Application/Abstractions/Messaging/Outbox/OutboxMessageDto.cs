namespace GedBanque.Application.Abstractions.Messaging.Outbox;

public sealed record OutboxMessageDto(
    Guid Id,
    Guid? BankId,
    string? AggregateType,
    Guid? AggregateId,
    string MessageType,
    string PayloadJson,
    string HeadersJson,
    OutboxStatus Status,
    DateTimeOffset OccurredAt,
    DateTimeOffset AvailableAt,
    DateTimeOffset? ProcessedAt,
    string? Error);
