namespace GedBanque.Application.Abstractions.Messaging.EventBus;

public sealed record EventEnvelope(
    string MessageType,
    string PayloadJson,
    string? HeadersJson = null,
    Guid? BankId = null,
    Guid? CorrelationId = null);
