using Microsoft.Extensions.Configuration;

namespace GedBanque.Infrastructure.Options.Extraction;

internal static class ExtractionOptionsResolver
{
    public static ExtractionOptions Resolve(IConfiguration config)
    {
        var section = config.GetSection("Extraction");

        static int ReadInt(IConfiguration s, string key, int fallback)
            => int.TryParse(s[key], out var v) ? v : fallback;

        return new ExtractionOptions
        {
            Engine = section["Engine"] ?? "Dummy",
            MaxFieldsPerRun = ReadInt(section, "MaxFieldsPerRun", 500),
            DefaultListTake = ReadInt(section, "DefaultListTake", 25)
        };
    }
}
