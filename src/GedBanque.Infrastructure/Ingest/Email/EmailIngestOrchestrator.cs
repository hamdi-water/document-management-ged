
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Abstractions.Ingest.Email;

namespace GedBanque.Infrastructure.Ingest.Email;

public sealed class EmailIngestOrchestrator
{
    private readonly IIngestJobStore _jobs;
    private readonly IIngestItemStore _items;
    private readonly IEmailMessageStore _emails;

    public EmailIngestOrchestrator(IIngestJobStore jobs, IIngestItemStore items, IEmailMessageStore emails)
    {
        _jobs = jobs;
        _items = items;
        _emails = emails;
    }

    // API/Worker peut fournir les pièces jointes (metadata) -> on crée job + items.
    public async Task<Guid> CreateEmailJobAsync(
        Guid bankId,
        Guid? createdByUserId,
        string? messageId,
        string? from,
        string? to,
        string? subject,
        DateTimeOffset? receivedAt,
        string? rawStorageKey,
        IReadOnlyList<EmailAttachmentMeta> attachments,
        CancellationToken ct)
    {
        var jobId = await _jobs.CreateAsync(bankId, IngestSourceType.Email, createdByUserId, dataJson: "{}", ct);

        await _emails.UpsertAsync(jobId, messageId, from, to, subject, receivedAt, rawStorageKey, ct);

        foreach (var a in attachments ?? Array.Empty<EmailAttachmentMeta>())
            await _items.AddAsync(jobId, a.FileName, a.MimeType, a.Size, ct);

        return jobId;
    }
}

public sealed record EmailAttachmentMeta(string FileName, string? MimeType, long? Size);
