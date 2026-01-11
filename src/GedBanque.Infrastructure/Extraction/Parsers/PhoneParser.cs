using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class PhoneParser
{

    private static readonly Regex PhoneRegex =
        new(@"(?<!\d)(?:\+?216|00216)?[ \-\.\/]?(?:\d[ \-\.\/]?){8}(?!\d)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<string> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

        text = TextNormalization.ArabicDigitsToLatin(text);

        var matches = PhoneRegex.Matches(text);
        if (matches.Count == 0) return Array.Empty<string>();

        var list = new List<string>();
        foreach (Match m in matches)
        {
            var normalized = NormalizePhone(m.Value);
            if (normalized is null) continue;
            list.Add(normalized);
        }

        return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string? ExtractBest(string? text)
        => ExtractCandidates(text).FirstOrDefault();


    public static string? NormalizePhone(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        raw = TextNormalization.ArabicDigitsToLatin(raw);

        // Garder digits + '+' seulement
        var cleaned = raw.Trim();
        cleaned = cleaned.Replace(" ", "").Replace("-", "").Replace(".", "").Replace("/", "");

        // cas 00216...
        if (cleaned.StartsWith("00216"))
            cleaned = "+216" + cleaned[5..];

        // cas 216XXXXXXXX (sans +)
        if (!cleaned.StartsWith("+") && cleaned.StartsWith("216") && cleaned.Length >= 11)
            cleaned = "+216" + cleaned[3..];

        // cas +216XXXXXXXX
        if (cleaned.StartsWith("+216"))
        {
            var digits = DigitsOnly(cleaned);
            // digits = "216XXXXXXXX"
            if (digits.Length == 11)
                return "+216" + digits[3..];
            return null;
        }

        // cas local 8 digits
        var local = DigitsOnly(cleaned);
        if (local.Length == 8)
            return local;

        return null;
    }

    private static string DigitsOnly(string s)
    {
        var chars = new List<char>(s.Length);
        foreach (var ch in s)
            if (char.IsDigit(ch)) chars.Add(ch);
        return new string(chars.ToArray());
    }
}
