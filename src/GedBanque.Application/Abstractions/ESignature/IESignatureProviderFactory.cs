namespace GedBanque.Application.Abstractions.ESignature;

public interface IESignatureProviderFactory
{
    IESignatureProvider Get(string providerName);
}
