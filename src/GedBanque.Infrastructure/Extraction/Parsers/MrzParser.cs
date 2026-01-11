using System.Text.RegularExpressions;
using GedBanque.Infrastructure.Extraction.Normalization;

namespace GedBanque.Infrastructure.Extraction.Parsers;

/// <summary>
/// MRZ parser minimal mais robuste (OCR):
/// - TD3: 2 lignes de 44 chars (passeport)
/// - TD1: 3 lignes de 30 chars (carte)
/// 
/// Il ne "valide" pas checksums (on pourra l'ajouter),
/// il retourne des blocs MRZ normalisés.
/// </summary>
public static class MrzParser
{
    private static readonly Regex AllowedMrzLine =
        new(@"^[A-Z0-9<]{25,44}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static IReadOnlyList<MrzBlock> ExtractBlocks(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<MrzBlock>();

        // Split lines + normalize heavily
        var lines = text
            .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeMrzLine)
            .Where(l => l.Length >= 25 && l.Contains('<'))
            .Where(l => AllowedMrzLine.IsMatch(l))
            .ToList();

        if (lines.Count < 2) return Array.Empty<MrzBlock>();

        var blocks = new List<MrzBlock>();

        // TD3 (2x44)
        for (int i = 0; i + 1 < lines.Count; i++)
        {
            var l1 = lines[i];
            var l2 = lines[i + 1];

            if (l1.Length == 44 && l2.Length == 44)
            {
                blocks.Add(new MrzBlock(MrzFormat.TD3, new[] { l1, l2 }));
            }
        }

        // TD1 (3x30)
        for (int i = 0; i + 2 < lines.Count; i++)
        {
            var a = lines[i];
            var b = lines[i + 1];
            var c = lines[i + 2];

            if (a.Length == 30 && b.Length == 30 && c.Length == 30)
            {
                blocks.Add(new MrzBlock(MrzFormat.TD1, new[] { a, b, c }));
            }
        }

        // Dédupe (mêmes lignes)
        return blocks
            .GroupBy(b => string.Join("\n", b.Lines), StringComparer.Ordinal)
            .Select(g => g.First())
            .ToList();
    }

    public static MrzBlock? ExtractBest(string? text)
    {
        var blocks = ExtractBlocks(text);
        if (blocks.Count == 0) return null;

        // Heuristique: TD3 prioritaire (passeport), sinon premier
        return blocks.FirstOrDefault(b => b.Format == MrzFormat.TD3) ?? blocks[0];
    }

    private static string NormalizeMrzLine(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

        // OCR-friendly normalization:
        // - uppercase
        // - convert arabic digits
        // - replace common OCR confusions (O->0 etc. est risqué => on ne le fait PAS par défaut)
        // - keep only A-Z 0-9 <
        raw = TextNormalization.ArabicDigitsToLatin(raw);
        raw = raw.Trim().ToUpperInvariant();

        var chars = new List<char>(raw.Length);
        foreach (var ch in raw)
        {
            if ((ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9') || ch == '<')
                chars.Add(ch);
        }

        // collapse: MRZ utilise < pour padding, donc pas de "whitespace"
        return new string(chars.ToArray());
    }
}

public enum MrzFormat
{
    TD3 = 1,
    TD1 = 2
}

public sealed record MrzBlock(MrzFormat Format, IReadOnlyList<string> Lines);
