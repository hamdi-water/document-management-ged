
namespace GedBanque.Application.Abstractions.Messaging.Outbox;

public interface IOutboxProcessor
{
    /// <summary>Traite une “batch” due. Retourne le nombre traité.</summary>
    Task<int> ProcessDueAsync(CancellationToken ct);
}
