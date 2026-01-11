using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class CinParser
{
    // CIN souvent 8 chiffres
    private static readonly Regex CinRegex =
        new(@"(?<!\d)\d{8}(?!\d)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<string> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

        text = TextNormalization.ArabicDigitsToLatin(text);

        var matches = CinRegex.Matches(text);
        if (matches.Count == 0) return Array.Empty<string>();

        return matches.Select(m => m.Value).Distinct().ToList();
    }

    public static string? ExtractBest(string? text)
        => ExtractCandidates(text).FirstOrDefault();
}
