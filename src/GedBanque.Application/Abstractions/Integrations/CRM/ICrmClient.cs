
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;

namespace GedBanque.Application.Abstractions.Integrations.CRM;

public interface ICrmClient
{
    Task<IntegrationResult<CrmUpsertCustomerResultDto>> UpsertCustomerAsync(CrmUpsertCustomerRequestDto request, CancellationToken ct);
}
