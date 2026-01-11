
namespace GedBanque.Application.Features.Integrations.Dtos;

public sealed record AmlScreeningRequestDto(
    string FullName,
    string? CinOrPassport,
    string? CountryCode,
    string? ExtraJson
);

public sealed record AmlHitDto(
    string Source,
    decimal Score,
    string MatchedName,
    string? DetailsJson
);

public sealed record AmlScreeningResultDto(
    bool HasHits,
    IReadOnlyList<AmlHitDto> Hits,
    string? ExtraJson
);
