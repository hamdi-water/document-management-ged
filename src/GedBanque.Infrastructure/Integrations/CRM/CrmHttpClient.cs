
using GedBanque.Application.Abstractions.Integrations.CRM;
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;
using GedBanque.Infrastructure.Integrations.Http;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Integrations.CRM;

public sealed class CrmHttpClient : IntegrationHttpClientBase, ICrmClient
{
    private readonly CrmOptions _opt;

    public CrmHttpClient(HttpClient http, IOptions<CrmOptions> opt, ILogger<CrmHttpClient> logger)
        : base(http, logger)
    {
        _opt = opt.Value;

        Require(_opt.BaseUrl, nameof(_opt.BaseUrl));
        Require(_opt.UpsertCustomerPath, nameof(_opt.UpsertCustomerPath));
    }

    public Task<IntegrationResult<CrmUpsertCustomerResultDto>> UpsertCustomerAsync(CrmUpsertCustomerRequestDto request, CancellationToken ct)
    {
        if (request is null)
            return Task.FromResult(IntegrationResult<CrmUpsertCustomerResultDto>.Fail("VALIDATION", "request is required."));

        if (string.IsNullOrWhiteSpace(request.ExternalKey))
            return Task.FromResult(IntegrationResult<CrmUpsertCustomerResultDto>.Fail("VALIDATION", "ExternalKey is required."));

        return PostJsonAsync<CrmUpsertCustomerRequestDto, CrmUpsertCustomerResultDto>(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, _opt.UpsertCustomerPath);
            ApplyAuth(req, _opt);
            return req;
        }, request, ct);
    }
}
