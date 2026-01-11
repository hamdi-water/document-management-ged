namespace GedBanque.Application.Abstractions.Messaging.Outbox;

public enum OutboxStatus : short
{
    Pending = 0,
    Processing = 1,
    Done = 2,
    Failed = 3
}
