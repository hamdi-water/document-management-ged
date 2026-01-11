using System.Globalization;
using System.Text;

namespace GedBanque.Infrastructure.Extraction.Normalization;

public static class TextNormalization
{
    public static string NormalizeWhitespace(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;
        var t = s.Trim();
        return System.Text.RegularExpressions.Regex.Replace(t, @"\s+", " ");
    }

    public static string RemoveNonAlnum(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
            if (char.IsLetterOrDigit(ch)) sb.Append(ch);
        return sb.ToString();
    }

    public static string ToUpperInvariant(string? s) => (s ?? string.Empty).ToUpperInvariant();

    // Convertit chiffres arabes (٠١٢٣٤٥٦٧٨٩) -> latin (0123456789)
    public static string ArabicDigitsToLatin(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;

        return s
            .Replace('٠', '0').Replace('١', '1').Replace('٢', '2').Replace('٣', '3').Replace('٤', '4')
            .Replace('٥', '5').Replace('٦', '6').Replace('٧', '7').Replace('٨', '8').Replace('٩', '9');
    }

    public static string DigitsOnly(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;
        s = ArabicDigitsToLatin(s);
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
            if (char.IsDigit(ch)) sb.Append(ch);
        return sb.ToString();
    }

    public static string NormalizeIban(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;
        var t = NormalizeWhitespace(s);
        t = ArabicDigitsToLatin(t);
        t = t.Replace(" ", "").Replace("-", "");
        return t.ToUpperInvariant();
    }

    public static decimal? ParseDecimalSmart(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        var t = ArabicDigitsToLatin(s);
        t = NormalizeWhitespace(t);

        // essaye invariant direct
        if (decimal.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out var v1))
            return v1;

        // remplace virgule par point (fr)
        var t2 = t.Replace(",", ".");
        if (decimal.TryParse(t2, NumberStyles.Any, CultureInfo.InvariantCulture, out var v2))
            return v2;

        return null;
    }
}
