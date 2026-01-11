
using GedBanque.Application.Abstractions.Integrations.AML;
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;
using GedBanque.Infrastructure.Integrations.Http;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Integrations.AML;

public sealed class AmlHttpClient : IntegrationHttpClientBase, IAmlClient
{
    private readonly AmlOptions _opt;

    public AmlHttpClient(HttpClient http, IOptions<AmlOptions> opt, ILogger<AmlHttpClient> logger)
        : base(http, logger)
    {
        _opt = opt.Value;

        Require(_opt.BaseUrl, nameof(_opt.BaseUrl));
        Require(_opt.ScreenPath, nameof(_opt.ScreenPath));
    }

    public Task<IntegrationResult<AmlScreeningResultDto>> ScreenAsync(AmlScreeningRequestDto request, CancellationToken ct)
    {
        if (request is null)
            return Task.FromResult(IntegrationResult<AmlScreeningResultDto>.Fail("VALIDATION", "request is required."));

        if (string.IsNullOrWhiteSpace(request.FullName))
            return Task.FromResult(IntegrationResult<AmlScreeningResultDto>.Fail("VALIDATION", "FullName is required."));

        return PostJsonAsync<AmlScreeningRequestDto, AmlScreeningResultDto>(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, _opt.ScreenPath);
            ApplyAuth(req, _opt);
            return req;
        }, request, ct);
    }
}
