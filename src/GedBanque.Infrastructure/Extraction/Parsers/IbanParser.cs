using System.Text;
using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class IbanParser
{
    private static readonly Regex IbanRegex =
        new(@"(?<![A-Z0-9])[A-Z]{2}[0-9]{2}[A-Z0-9]{10,30}(?![A-Z0-9])",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<string> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

        var normalized = TextNormalization.NormalizeIban(text);
        if (string.IsNullOrWhiteSpace(normalized)) return Array.Empty<string>();

        var matches = IbanRegex.Matches(normalized);
        if (matches.Count == 0) return Array.Empty<string>();

        return matches
            .Select(m => m.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string? ExtractBest(string? text)
    {
        var cands = ExtractCandidates(text);
        foreach (var iban in cands)
            if (IsValid(iban))
                return iban;
        return cands.FirstOrDefault();
    }

    // IBAN mod97 standard check
    public static bool IsValid(string? iban)
    {
        if (string.IsNullOrWhiteSpace(iban)) return false;
        iban = TextNormalization.NormalizeIban(iban);

        if (iban.Length < 15 || iban.Length > 34) return false;

        // Move first 4 chars to end
        var rearranged = iban[4..] + iban[..4];

        // Convert letters to numbers (A=10..Z=35)
        var sb = new StringBuilder(rearranged.Length * 2);
        foreach (var ch in rearranged)
        {
            if (char.IsDigit(ch)) sb.Append(ch);
            else if (ch is >= 'A' and <= 'Z') sb.Append((ch - 'A' + 10).ToString());
            else return false;
        }

        // Streaming mod 97 to avoid huge integer
        int mod = 0;
        foreach (var c in sb.ToString())
            mod = (mod * 10 + (c - '0')) % 97;

        return mod == 1;
    }
}
