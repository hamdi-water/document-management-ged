
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;

namespace GedBanque.Application.Abstractions.Integrations.AML;

public interface IAmlClient
{
    Task<IntegrationResult<AmlScreeningResultDto>> ScreenAsync(AmlScreeningRequestDto request, CancellationToken ct);
}
