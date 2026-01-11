
namespace GedBanque.Application.Features.Integrations.Dtos;

public sealed record CrmUpsertCustomerRequestDto(
    string ExternalKey,      
    string? FirstName,
    string? LastName,
    string? Phone,
    string? Email,
    string? ExtraJson
);

public sealed record CrmUpsertCustomerResultDto(
    string CrmId,
    string Status,
    string? ExtraJson
);
