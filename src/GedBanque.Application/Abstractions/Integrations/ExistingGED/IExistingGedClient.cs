
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;

namespace GedBanque.Application.Abstractions.Integrations.ExistingGED;

public interface IExistingGedClient
{
    Task<IntegrationResult<ExistingGedDocumentMetadataDto>> GetDocumentMetadataAsync(string externalId, CancellationToken ct);

    Task<IntegrationResult<ExistingGedUploadResultDto>> UploadDocumentAsync(ExistingGedUploadRequestDto request, CancellationToken ct);
}
