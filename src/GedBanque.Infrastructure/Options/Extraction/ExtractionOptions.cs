namespace GedBanque.Infrastructure.Options.Extraction;

public sealed class ExtractionOptions
{
    public string Engine { get; init; } = "Dummy";
    public int MaxFieldsPerRun { get; init; } = 500;
    public int DefaultListTake { get; init; } = 25;
}
