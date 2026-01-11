using System.Security.Cryptography;
using System.Text;

namespace GedBanque.Infrastructure.ESignature;

/// <summary>
/// Vérification webhook HMAC SHA256 (hex ou base64).
/// </summary>
public static class ESignatureWebhookVerifier
{
    public static bool VerifyHmacSha256(string secret, string rawPayload, string signatureHexOrBase64)
    {
        if (string.IsNullOrWhiteSpace(secret)) return false;
        if (string.IsNullOrWhiteSpace(rawPayload)) return false;
        if (string.IsNullOrWhiteSpace(signatureHexOrBase64)) return false;

        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(rawPayload);

        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(data);

        var sig = signatureHexOrBase64.Trim();

        // accept hex
        var hex = ConvertToHex(hash);
        if (FixedTimeEquals(hex, sig)) return true;

        // accept base64
        var b64 = Convert.ToBase64String(hash);
        if (FixedTimeEquals(b64, sig)) return true;

        return false;
    }

    private static string ConvertToHex(byte[] bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        if (a.Length != b.Length) return false;

        var diff = 0;
        for (var i = 0; i < a.Length; i++)
            diff |= char.ToUpperInvariant(a[i]) ^ char.ToUpperInvariant(b[i]);

        return diff == 0;
    }
}
