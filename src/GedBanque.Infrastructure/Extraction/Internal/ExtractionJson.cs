using System.Text.Json;
using System.Text.Json.Serialization;

namespace GedBanque.Infrastructure.Extraction.Internal;

internal static class ExtractionJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public static string Serialize(object value) => JsonSerializer.Serialize(value, Options);

    public static string Normalize(string? json) => string.IsNullOrWhiteSpace(json) ? "{}" : json!;
}
