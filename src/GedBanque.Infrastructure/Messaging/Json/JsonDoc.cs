using System.Text;
using System.Text.Json;

namespace GedBanque.Infrastructure.Messaging.Json;

public static class JsonDoc
{
    // ------------------------------------------------------------
    // String JSON helpers
    // ------------------------------------------------------------

    /// <summary>Returns valid JSON (fallback "{}"). Does not enforce object.</summary>
    public static string EnsureJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return "{}";

        try
        {
            using var _ = JsonDocument.Parse(json);
            return json;
        }
        catch
        {
            return "{}";
        }
    }

    /// <summary>Returns valid JSON OBJECT string (fallback "{}").</summary>
    public static string EnsureObjectJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return "{}";

        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object ? json : "{}";
        }
        catch
        {
            return "{}";
        }
    }

    /// <summary>
    /// Merge headers (JSON object string) + optional correlationId into one JSON object string.
    /// Always returns a JSON object string.
    /// </summary>
    public static string MergeHeaders(string? headersJson, Guid? correlationId)
    {
        var baseJson = EnsureObjectJson(headersJson);

        if (correlationId is null || correlationId == Guid.Empty)
            return baseJson;

        try
        {
            using var doc = JsonDocument.Parse(baseJson);

            using var ms = new MemoryStream();
            using (var writer = new Utf8JsonWriter(ms))
            {
                writer.WriteStartObject();

                foreach (var p in doc.RootElement.EnumerateObject())
                    p.WriteTo(writer);

                writer.WriteString("correlation_id", correlationId.Value.ToString());

                writer.WriteEndObject();
            }

            return Encoding.UTF8.GetString(ms.ToArray());
        }
        catch
        {
            return $"{{\"correlation_id\":\"{correlationId}\"}}";
        }
    }

    /// <summary>
    /// Overload: if entity JSON columns are string, just return normalized JSON.
    /// </summary>
    public static string ToJson(string? json) => EnsureJson(json);

    // ------------------------------------------------------------
    // JsonDocument helpers (keep them for other modules if needed)
    // ------------------------------------------------------------

    public static JsonDocument Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return JsonDocument.Parse("{}");

        return JsonDocument.Parse(json);
    }

    public static JsonDocument ParseObjectOrEmpty(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return JsonDocument.Parse("{}");

        try
        {
            var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                ? doc
                : JsonDocument.Parse("{}");
        }
        catch
        {
            return JsonDocument.Parse("{}");
        }
    }

    public static string ToJson(JsonDocument? doc)
    {
        if (doc is null) return "{}";
        try { return doc.RootElement.GetRawText(); }
        catch { return "{}"; }
    }

    // ------------------------------------------------------------
    // Date helpers (timestamptz scaffolded as DateTime in entities)
    // ------------------------------------------------------------

    public static DateTime ToUtcDateTime(DateTimeOffset dto) => dto.UtcDateTime;

    public static DateTimeOffset ToUtcOffset(DateTime dt)
    {
        var utc = dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        return new DateTimeOffset(utc);
    }

    public static DateTimeOffset? ToUtcOffset(DateTime? dt)
        => dt is null ? null : ToUtcOffset(dt.Value);
}
