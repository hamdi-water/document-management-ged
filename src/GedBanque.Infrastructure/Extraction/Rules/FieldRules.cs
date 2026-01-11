namespace GedBanque.Infrastructure.Extraction.Rules;

public static class FieldRules
{
    // Choisit la meilleure valeur par FieldKey (confidence max, sinon première)
    public static IReadOnlyList<T> PickBestPerKey<T>(
        IEnumerable<T> items,
        Func<T, string> key,
        Func<T, decimal?> confidence)
    {
        var best = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);

        foreach (var it in items)
        {
            var k = key(it);
            if (string.IsNullOrWhiteSpace(k)) continue;

            if (!best.TryGetValue(k, out var current))
            {
                best[k] = it;
                continue;
            }

            var c1 = confidence(current) ?? 0m;
            var c2 = confidence(it) ?? 0m;

            if (c2 > c1)
                best[k] = it;
        }

        return best.Values.ToList();
    }

    public static IReadOnlyList<T> DistinctByValue<T>(
        IEnumerable<T> items,
        Func<T, string?> value)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<T>();

        foreach (var it in items)
        {
            var v = value(it);
            if (string.IsNullOrWhiteSpace(v)) continue;

            if (set.Add(v.Trim()))
                list.Add(it);
        }

        return list;
    }
}
