
namespace GedBanque.Application.Features.Integrations.Dtos;

public sealed record CoreBankingCustomerDto(
    string Cif,
    string? Cin,
    string? FirstName,
    string? LastName,
    string? Phone,
    string? Email,
    string? Address,
    string? ExtraJson 
);

public sealed record CoreBankingAccountDto(
    string AccountId,
    string? Iban,
    string? Currency,
    decimal? Balance,
    string? Status,
    string? ExtraJson
);

public sealed record CoreBankingCreateLoanApplicationRequestDto(
    string CustomerCif,
    decimal Amount,
    string Currency,
    int? TenorMonths,
    string? Purpose,
    string? ExtraJson
);

public sealed record CoreBankingCreateLoanApplicationResultDto(
    string ApplicationId,
    string Status,
    string? ExtraJson
);
