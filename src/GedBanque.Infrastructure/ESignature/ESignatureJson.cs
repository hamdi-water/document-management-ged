using System.Text.Json;
using System.Text.Json.Serialization;

namespace GedBanque.Infrastructure.ESignature;

internal static class ESignatureJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public static string Serialize(object value) => JsonSerializer.Serialize(value, Options);

    public static bool TryGetString(string json, string propertyName, out string? value)
    {
        value = null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String)
            {
                value = prop.GetString();
                return true;
            }
        }
        catch { /* ignore */ }

        return false;
    }
}
