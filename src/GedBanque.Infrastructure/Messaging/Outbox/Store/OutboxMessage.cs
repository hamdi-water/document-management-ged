namespace GedBanque.Infrastructure.Messaging.Outbox.Store;

public sealed class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset OccurredOn { get; set; } = DateTimeOffset.UtcNow;

    public string Type { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset? ProcessedOn { get; set; }
    public string? Error { get; set; }

    public int AttemptCount { get; set; }
    public DateTimeOffset? NextRetryOn { get; set; }
}
