
using System.Text.Json;

namespace GedBanque.Infrastructure.Common;

internal static class EfValueConverters
{
    internal static string JsonToString(JsonDocument? doc)
        => doc is null ? "{}" : doc.RootElement.GetRawText();

    internal static JsonDocument StringToJson(string? json)
        => JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);

    internal static DateTimeOffset ToUtcOffset(DateTime dt)
    {
        var utc = dt.Kind switch
        {
            DateTimeKind.Utc => dt,
            DateTimeKind.Local => dt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
        };
        return new DateTimeOffset(utc);
    }

    internal static DateTimeOffset? ToUtcOffset(DateTime? dt)
        => dt is null ? null : ToUtcOffset(dt.Value);
}
