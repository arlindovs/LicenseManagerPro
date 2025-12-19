using System.Security.Cryptography;
using LicenseManager.Core.Services.Interfaces;

namespace LicenseManager.Core.Services;

/// <summary>
/// RSA cryptography service for signing and verifying license data.
/// Serviço de criptografia RSA para assinatura e verificação de dados de licença.
/// </summary>
public class RsaCryptographyService : IRsaCryptographyService
{
    private RSA? _rsa;
    private bool _disposed;

    /// <summary>
    /// Key size in bits (2048 is recommended minimum for security).
    /// Tamanho da chave em bits (2048 é o mínimo recomendado para segurança).
    /// </summary>
    private const int KeySize = 2048;

    /// <summary>
    /// Creates a new instance with a fresh RSA key pair.
    /// Cria uma nova instância com um novo par de chaves RSA.
    /// </summary>
    public RsaCryptographyService()
    {
        _rsa = RSA.Create(KeySize);
    }

    /// <summary>
    /// Creates a new instance with an existing private key.
    /// Cria uma nova instância com uma chave privada existente.
    /// </summary>
    /// <param name="privateKeyPem">Private key in PEM format. / Chave privada em formato PEM.</param>
    public RsaCryptographyService(string privateKeyPem)
    {
        _rsa = RSA.Create();
        ImportPrivateKey(privateKeyPem);
    }

    /// <inheritdoc />
    public bool HasKeyPair => _rsa != null;

    /// <inheritdoc />
    public byte[] SignData(byte[] data)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(data);

        if (_rsa == null)
        {
            throw new InvalidOperationException(
                "RSA key not initialized. / Chave RSA não inicializada.");
        }

        // Sign using RSA-SHA256 with PKCS#1 v1.5 padding
        // Assina usando RSA-SHA256 com padding PKCS#1 v1.5
        return _rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    /// <inheritdoc />
    public bool VerifySignature(byte[] data, byte[] signature)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(signature);

        if (_rsa == null)
        {
            throw new InvalidOperationException(
                "RSA key not initialized. / Chave RSA não inicializada.");
        }

        try
        {
            // Verify using RSA-SHA256 with PKCS#1 v1.5 padding
            // Verifica usando RSA-SHA256 com padding PKCS#1 v1.5
            return _rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
        catch (CryptographicException)
        {
            // Invalid signature format / Formato de assinatura inválido
            return false;
        }
    }

    /// <inheritdoc />
    public string ExportPublicKey()
    {
        ThrowIfDisposed();

        if (_rsa == null)
        {
            throw new InvalidOperationException(
                "RSA key not initialized. / Chave RSA não inicializada.");
        }

        // Export public key in PEM format
        // Exporta chave pública em formato PEM
        return _rsa.ExportRSAPublicKeyPem();
    }

    /// <inheritdoc />
    public string ExportPrivateKey()
    {
        ThrowIfDisposed();

        if (_rsa == null)
        {
            throw new InvalidOperationException(
                "RSA key not initialized. / Chave RSA não inicializada.");
        }

        // Export private key in PEM format
        // Exporta chave privada em formato PEM
        return _rsa.ExportRSAPrivateKeyPem();
    }

    /// <inheritdoc />
    public void ImportPublicKey(string publicKeyPem)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(publicKeyPem);

        _rsa ??= RSA.Create();
        _rsa.ImportFromPem(publicKeyPem.AsSpan());
    }

    /// <inheritdoc />
    public void ImportPrivateKey(string privateKeyPem)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(privateKeyPem);

        _rsa ??= RSA.Create();
        _rsa.ImportFromPem(privateKeyPem.AsSpan());
    }

    /// <summary>
    /// Saves the key pair to files.
    /// Salva o par de chaves em arquivos.
    /// </summary>
    /// <param name="publicKeyPath">Path for public key file. / Caminho para arquivo de chave pública.</param>
    /// <param name="privateKeyPath">Path for private key file. / Caminho para arquivo de chave privada.</param>
    public void SaveKeyPair(string publicKeyPath, string privateKeyPath)
    {
        ThrowIfDisposed();

        File.WriteAllText(publicKeyPath, ExportPublicKey());
        File.WriteAllText(privateKeyPath, ExportPrivateKey());
    }

    /// <summary>
    /// Loads the key pair from files.
    /// Carrega o par de chaves de arquivos.
    /// </summary>
    /// <param name="privateKeyPath">Path to private key file. / Caminho para arquivo de chave privada.</param>
    public void LoadPrivateKey(string privateKeyPath)
    {
        ThrowIfDisposed();

        if (!File.Exists(privateKeyPath))
        {
            throw new FileNotFoundException(
                $"Private key file not found: {privateKeyPath} / Arquivo de chave privada não encontrado: {privateKeyPath}");
        }

        var privateKeyPem = File.ReadAllText(privateKeyPath);
        ImportPrivateKey(privateKeyPem);
    }

    /// <summary>
    /// Loads the public key from a file.
    /// Carrega a chave pública de um arquivo.
    /// </summary>
    /// <param name="publicKeyPath">Path to public key file. / Caminho para arquivo de chave pública.</param>
    public void LoadPublicKey(string publicKeyPath)
    {
        ThrowIfDisposed();

        if (!File.Exists(publicKeyPath))
        {
            throw new FileNotFoundException(
                $"Public key file not found: {publicKeyPath} / Arquivo de chave pública não encontrado: {publicKeyPath}");
        }

        var publicKeyPem = File.ReadAllText(publicKeyPath);
        ImportPublicKey(publicKeyPem);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(RsaCryptographyService));
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_disposed)
        {
            _rsa?.Dispose();
            _rsa = null;
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}
