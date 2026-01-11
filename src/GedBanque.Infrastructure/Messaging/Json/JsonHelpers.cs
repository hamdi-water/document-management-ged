using System.Text.Json;

namespace GedBanque.Infrastructure.Messaging.Json;

internal static class JsonHelpers
{
    public static JsonDocument Parse(string? json)
        => JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);

    public static string ToRaw(JsonDocument? doc)
        => doc?.RootElement.GetRawText() ?? "{}";

    public static DateTime ToUtcDateTime(DateTimeOffset dto) => dto.UtcDateTime;

    public static DateTimeOffset ToUtcOffset(DateTime dt)
    {
        var utc = dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        return new DateTimeOffset(utc);
    }

    public static DateTimeOffset? ToUtcOffset(DateTime? dt)
        => dt is null ? null : ToUtcOffset(dt.Value);

    public static string MergeHeaders(string? headersJson, Guid? correlationId)
    {
        // Merge safe en JSON object
        var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(headersJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(headersJson);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var p in doc.RootElement.EnumerateObject())
                        dict[p.Name] = p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() : p.Value.ToString();
                }
            }
            catch
            {
                // ignore invalid json
            }
        }

        if (correlationId.HasValue)
            dict["correlationId"] = correlationId.Value.ToString();

        return JsonSerializer.Serialize(dict);
    }
}
