namespace LicenseManager.Core.Services.Interfaces;

/// <summary>
/// Interface for RSA cryptography operations.
/// Interface para operações de criptografia RSA.
/// </summary>
public interface IRsaCryptographyService : IDisposable
{
    /// <summary>
    /// Signs the provided data using RSA-SHA256.
    /// Assina os dados fornecidos usando RSA-SHA256.
    /// </summary>
    /// <param name="data">Data to sign. / Dados para assinar.</param>
    /// <returns>Digital signature. / Assinatura digital.</returns>
    byte[] SignData(byte[] data);

    /// <summary>
    /// Verifies the signature of the provided data.
    /// Verifica a assinatura dos dados fornecidos.
    /// </summary>
    /// <param name="data">Original data. / Dados originais.</param>
    /// <param name="signature">Signature to verify. / Assinatura para verificar.</param>
    /// <returns>True if signature is valid. / Verdadeiro se a assinatura for válida.</returns>
    bool VerifySignature(byte[] data, byte[] signature);

    /// <summary>
    /// Exports the public key in PEM format.
    /// Exporta a chave pública em formato PEM.
    /// </summary>
    /// <returns>Public key PEM string. / String PEM da chave pública.</returns>
    string ExportPublicKey();

    /// <summary>
    /// Exports the private key in PEM format.
    /// Exporta a chave privada em formato PEM.
    /// </summary>
    /// <returns>Private key PEM string. / String PEM da chave privada.</returns>
    string ExportPrivateKey();

    /// <summary>
    /// Imports a public key from PEM format.
    /// Importa uma chave pública em formato PEM.
    /// </summary>
    /// <param name="publicKeyPem">Public key PEM string. / String PEM da chave pública.</param>
    void ImportPublicKey(string publicKeyPem);

    /// <summary>
    /// Imports a private key from PEM format.
    /// Importa uma chave privada em formato PEM.
    /// </summary>
    /// <param name="privateKeyPem">Private key PEM string. / String PEM da chave privada.</param>
    void ImportPrivateKey(string privateKeyPem);

    /// <summary>
    /// Checks if the service has a valid key pair loaded.
    /// Verifica se o serviço tem um par de chaves válido carregado.
    /// </summary>
    bool HasKeyPair { get; }
}
