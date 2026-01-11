
using GedBanque.Application.Abstractions.Integrations.Common;
using GedBanque.Application.Features.Integrations.Dtos;

namespace GedBanque.Application.Abstractions.Integrations.CoreBanking;

public interface ICoreBankingClient
{
    Task<IntegrationResult<CoreBankingCustomerDto>> GetCustomerByCifAsync(string cif, CancellationToken ct);

    Task<IntegrationResult<IReadOnlyList<CoreBankingAccountDto>>> GetAccountsByCifAsync(string cif, CancellationToken ct);

    Task<IntegrationResult<CoreBankingCreateLoanApplicationResultDto>> CreateLoanApplicationAsync(
        CoreBankingCreateLoanApplicationRequestDto request,
        CancellationToken ct);
}
