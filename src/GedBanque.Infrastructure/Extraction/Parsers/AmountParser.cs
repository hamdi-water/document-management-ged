using System.Globalization;
using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class AmountParser
{
    // Capture montants: 1 234,500 / 1234.50 / 1.234,50 etc.
    private static readonly Regex AmountRegex =
        new(@"(?<!\d)(\d{1,3}(?:[ \u00A0\.,]\d{3})*(?:[.,]\d{2,3})?|\d+(?:[.,]\d{2,3})?)(?!\d)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<decimal> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<decimal>();

        text = TextNormalization.ArabicDigitsToLatin(text);

        var matches = AmountRegex.Matches(text);
        if (matches.Count == 0) return Array.Empty<decimal>();

        var list = new List<decimal>();

        foreach (Match m in matches)
        {
            var raw = m.Groups[1].Value;
            var v = Parse(raw);
            if (v.HasValue) list.Add(v.Value);
        }

        return list;
    }

    public static decimal? ExtractBest(string? text)
    {
        var vals = ExtractCandidates(text);
        if (vals.Count == 0) return null;

        // heuristic: le plus grand montant est souvent "Total" / "Montant"
        return vals.Max();
    }

    public static decimal? Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        var t = TextNormalization.NormalizeWhitespace(raw);
        t = TextNormalization.ArabicDigitsToLatin(t);

        // remove spaces + NBSP used as thousand separators
        t = t.Replace(" ", "").Replace("\u00A0", "");

        // Try invariant directly
        if (decimal.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out var v1))
            return v1;

        // Case "1.234,56" => remove thousands '.', replace ',' with '.'
        // Heuristic: if contains both '.' and ',', last separator is decimal
        if (t.Contains('.') && t.Contains(','))
        {
            var lastDot = t.LastIndexOf('.');
            var lastComma = t.LastIndexOf(',');
            if (lastComma > lastDot)
            {
                t = t.Replace(".", "");
                t = t.Replace(",", ".");
            }
            else
            {
                t = t.Replace(",", "");
            }

            if (decimal.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out var v2))
                return v2;
        }

        // Simple french: "1234,56" => "1234.56"
        var t2 = t.Replace(",", ".");
        if (decimal.TryParse(t2, NumberStyles.Any, CultureInfo.InvariantCulture, out var v3))
            return v3;

        return null;
    }
}
