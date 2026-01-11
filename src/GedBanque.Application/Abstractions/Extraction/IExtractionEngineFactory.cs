namespace GedBanque.Application.Abstractions.Extraction;

public interface IExtractionEngineFactory
{
    IExtractionEngine Get(string engineName);
}
