using System.Text.RegularExpressions;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class EmailParser
{
    private static readonly Regex EmailRegex =
        new(@"(?<![A-Z0-9._%+\-])[A-Z0-9._%+\-]+@[A-Z0-9.\-]+\.[A-Z]{2,}(?![A-Z0-9._%+\-])",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static IReadOnlyList<string> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

        var matches = EmailRegex.Matches(text);
        if (matches.Count == 0) return Array.Empty<string>();

        return matches
            .Select(m => m.Value.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string? ExtractBest(string? text)
        => ExtractCandidates(text).FirstOrDefault();
}
