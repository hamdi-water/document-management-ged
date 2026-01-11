namespace GedBanque.Infrastructure.Options.Pdf;

public sealed class PdfOptions
{
    /// <summary>Default extractor engine name. Example: "pdfpig" or "dummy".</summary>
    public string DefaultTextExtractor { get; set; } = "pdfpig";

    /// <summary>Security cap.</summary>
    public int MaxBytes { get; set; } = 20 * 1024 * 1024; // 20MB

    /// <summary>Default max pages to parse if not specified by caller.</summary>
    public int DefaultMaxPages { get; set; } = 40;
}
