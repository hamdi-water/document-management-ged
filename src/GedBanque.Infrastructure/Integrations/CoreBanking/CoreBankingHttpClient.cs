
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Abstractions.Integrations.CoreBanking;
using GedBanque.Application.Features.Integrations.Dtos;
using GedBanque.Infrastructure.Integrations.Http;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Integrations.CoreBanking;

public sealed class CoreBankingHttpClient : IntegrationHttpClientBase, ICoreBankingClient
{
    private readonly CoreBankingOptions _opt;

    public CoreBankingHttpClient(HttpClient http, IOptions<CoreBankingOptions> opt, ILogger<CoreBankingHttpClient> logger)
        : base(http, logger)
    {
        _opt = opt.Value;

        Require(_opt.BaseUrl, nameof(_opt.BaseUrl));
        Require(_opt.GetCustomerByCifPath, nameof(_opt.GetCustomerByCifPath));
        Require(_opt.GetAccountsByCifPath, nameof(_opt.GetAccountsByCifPath));
        Require(_opt.CreateLoanApplicationPath, nameof(_opt.CreateLoanApplicationPath));
    }

    public Task<IntegrationResult<CoreBankingCustomerDto>> GetCustomerByCifAsync(string cif, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cif))
            return Task.FromResult(IntegrationResult<CoreBankingCustomerDto>.Fail("VALIDATION", "cif is required."));

        return SendJsonAsync<CoreBankingCustomerDto>(() =>
        {
            var path = FormatPath(_opt.GetCustomerByCifPath, ("cif", cif.Trim()));
            var req = new HttpRequestMessage(HttpMethod.Get, path);
            ApplyAuth(req, _opt);
            return req;
        }, ct);
    }

    public Task<IntegrationResult<IReadOnlyList<CoreBankingAccountDto>>> GetAccountsByCifAsync(string cif, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cif))
            return Task.FromResult(IntegrationResult<IReadOnlyList<CoreBankingAccountDto>>.Fail("VALIDATION", "cif is required."));

        return SendJsonAsync<IReadOnlyList<CoreBankingAccountDto>>(() =>
        {
            var path = FormatPath(_opt.GetAccountsByCifPath, ("cif", cif.Trim()));
            var req = new HttpRequestMessage(HttpMethod.Get, path);
            ApplyAuth(req, _opt);
            return req;
        }, ct);
    }

    public Task<IntegrationResult<CoreBankingCreateLoanApplicationResultDto>> CreateLoanApplicationAsync(
        CoreBankingCreateLoanApplicationRequestDto request,
        CancellationToken ct)
    {
        if (request is null)
            return Task.FromResult(IntegrationResult<CoreBankingCreateLoanApplicationResultDto>.Fail("VALIDATION", "request is required."));

        return PostJsonAsync<CoreBankingCreateLoanApplicationRequestDto, CoreBankingCreateLoanApplicationResultDto>(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, _opt.CreateLoanApplicationPath);
            ApplyAuth(req, _opt);
            return req;
        }, request, ct);
    }
}
