namespace GedBanque.Infrastructure.Options.Ocr;

public sealed class OcrOptions
{
    public string DefaultEngine { get; set; } = "dummy";

    public int MaxBytes { get; set; } = 15 * 1024 * 1024; // 15MB
}
