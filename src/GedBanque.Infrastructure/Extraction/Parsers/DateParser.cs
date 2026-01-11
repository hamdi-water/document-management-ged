using System.Globalization;
using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

public static class DateParser
{

    private static readonly Regex DateRegex =
        new(@"(?<!\d)(\d{1,2})[\/\.\-](\d{1,2})[\/\.\-](\d{2,4})(?!\d)|(?<!\d)(\d{4})[\/\.\-](\d{1,2})[\/\.\-](\d{1,2})(?!\d)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<DateOnly> ExtractCandidates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<DateOnly>();

        text = TextNormalization.ArabicDigitsToLatin(text);

        var matches = DateRegex.Matches(text);
        if (matches.Count == 0) return Array.Empty<DateOnly>();

        var dates = new List<DateOnly>();

        foreach (Match m in matches)
        {
            // pattern 1: dd/mm/yyyy
            if (m.Groups[1].Success)
            {
                var d = ParseDmy(m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value);
                if (d.HasValue) dates.Add(d.Value);
                continue;
            }

            // pattern 2: yyyy-mm-dd
            if (m.Groups[4].Success)
            {
                var d = ParseYmd(m.Groups[4].Value, m.Groups[5].Value, m.Groups[6].Value);
                if (d.HasValue) dates.Add(d.Value);
            }
        }

        return dates.Distinct().ToList();
    }

    public static DateOnly? ExtractBest(string? text)
    {
        var dates = ExtractCandidates(text);
        return dates.Count == 0 ? null : dates.Min(); // souvent la plus ancienne = date naissance, etc.
    }

    private static DateOnly? ParseDmy(string dd, string mm, string yy)
    {
        if (!int.TryParse(dd, out var d) || !int.TryParse(mm, out var m) || !int.TryParse(yy, out var y))
            return null;

        if (y < 100) y += 2000; // heuristique simple

        try { return new DateOnly(y, m, d); }
        catch { return null; }
    }

    private static DateOnly? ParseYmd(string yyyy, string mm, string dd)
    {
        if (!int.TryParse(yyyy, out var y) || !int.TryParse(mm, out var m) || !int.TryParse(dd, out var d))
            return null;

        try { return new DateOnly(y, m, d); }
        catch { return null; }
    }
}
