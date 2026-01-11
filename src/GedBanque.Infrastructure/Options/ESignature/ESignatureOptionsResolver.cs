using Microsoft.Extensions.Configuration;

namespace GedBanque.Infrastructure.Options.ESignature;

internal static class ESignatureOptionsResolver
{
    public static ESignatureOptions Resolve(IConfiguration config)
    {
        var section = config.GetSection("ESignature");

        static int ReadInt(IConfiguration s, string key, int fallback)
            => int.TryParse(s[key], out var v) ? v : fallback;

        return new ESignatureOptions
        {
            Provider = section["Provider"] ?? "Dummy",
            BaseUrl = section["BaseUrl"],
            ApiKey = section["ApiKey"],
            WebhookSecret = section["WebhookSecret"],
            TimeoutSeconds = ReadInt(section, "TimeoutSeconds", 30),
            MaxRetries = ReadInt(section, "MaxRetries", 3)
        };
    }
}
