using System.Text;
using System.Text.Json;
using LicenseManager.Core.Data;
using LicenseManager.Core.Models;
using LicenseManager.Core.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LicenseManager.Core.Services;

/// <summary>
/// Service for generating and validating software licenses.
/// Serviço para geração e validação de licenças de software.
/// </summary>
public class LicenseService : ILicenseService
{
    private readonly LicenseDbContext _dbContext;
    private readonly IRsaCryptographyService _cryptoService;

    /// <summary>
    /// JSON serializer options for license payload.
    /// Opções de serialização JSON para payload da licença.
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Separator between payload and signature in the license key.
    /// Separador entre payload e assinatura na chave de licença.
    /// </summary>
    private const char PayloadSeparator = '.';

    /// <summary>
    /// Creates a new instance of the license service.
    /// Cria uma nova instância do serviço de licenças.
    /// </summary>
    /// <param name="dbContext">Database context. / Contexto do banco de dados.</param>
    /// <param name="cryptoService">RSA cryptography service. / Serviço de criptografia RSA.</param>
    public LicenseService(LicenseDbContext dbContext, IRsaCryptographyService cryptoService)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));
    }

    /// <inheritdoc />
    public async Task<string> GenerateLicenseAsync(
        Guid clientId,
        Guid productId,
        string authorizedModules,
        DateTime expirationDate)
    {
        // Validate that client exists / Valida se o cliente existe
        var clientExists = await _dbContext.Clients.AnyAsync(c => c.Id == clientId);
        if (!clientExists)
        {
            throw new InvalidOperationException(
                $"Client with ID {clientId} not found. / Cliente com ID {clientId} não encontrado.");
        }

        // Validate that product exists / Valida se o produto existe
        var productExists = await _dbContext.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
        {
            throw new InvalidOperationException(
                $"Product with ID {productId} not found. / Produto com ID {productId} não encontrado.");
        }

        // Create license payload / Cria payload da licença
        var payload = new LicensePayload
        {
            LicenseId = Guid.NewGuid(),
            ClientId = clientId,
            ProductId = productId,
            ExpirationDate = expirationDate.ToUniversalTime(),
            AuthorizedModules = authorizedModules,
            IssuedAt = DateTime.UtcNow
        };

        // Serialize payload to JSON / Serializa payload para JSON
        var payloadJson = JsonSerializer.Serialize(payload, JsonOptions);
        var payloadBytes = Encoding.UTF8.GetBytes(payloadJson);

        // Sign the payload / Assina o payload
        var signature = _cryptoService.SignData(payloadBytes);

        // Combine payload + signature into Base64 license key
        // Combina payload + assinatura em chave de licença Base64
        var payloadBase64 = Convert.ToBase64String(payloadBytes);
        var signatureBase64 = Convert.ToBase64String(signature);

        return $"{payloadBase64}{PayloadSeparator}{signatureBase64}";
    }

    /// <inheritdoc />
    public ValidationResult ValidateLicense(string licenseKey, string? requiredModule = null)
    {
        if (string.IsNullOrWhiteSpace(licenseKey))
        {
            return ValidationResult.Invalid("License key is empty. / Chave de licença está vazia.");
        }

        try
        {
            // Split license key into payload and signature
            // Divide a chave de licença em payload e assinatura
            var parts = licenseKey.Split(PayloadSeparator);
            if (parts.Length != 2)
            {
                return ValidationResult.Invalid("Invalid license format. / Formato de licença inválido.");
            }

            var payloadBase64 = parts[0];
            var signatureBase64 = parts[1];

            // Decode Base64 / Decodifica Base64
            byte[] payloadBytes;
            byte[] signatureBytes;

            try
            {
                payloadBytes = Convert.FromBase64String(payloadBase64);
                signatureBytes = Convert.FromBase64String(signatureBase64);
            }
            catch (FormatException)
            {
                return ValidationResult.Invalid("Invalid Base64 encoding. / Codificação Base64 inválida.");
            }

            // Verify signature / Verifica assinatura
            if (!_cryptoService.VerifySignature(payloadBytes, signatureBytes))
            {
                return ValidationResult.Invalid("License signature verification failed. / Verificação de assinatura da licença falhou.");
            }

            // Deserialize payload / Deserializa payload
            var payloadJson = Encoding.UTF8.GetString(payloadBytes);
            var payload = JsonSerializer.Deserialize<LicensePayload>(payloadJson, JsonOptions);

            if (payload == null)
            {
                return ValidationResult.Invalid("Failed to parse license payload. / Falha ao analisar payload da licença.");
            }

            // Check expiration / Verifica expiração
            if (payload.ExpirationDate < DateTime.UtcNow)
            {
                return ValidationResult.Expired(payload);
            }

            // Check module authorization if required / Verifica autorização de módulo se necessário
            if (!string.IsNullOrWhiteSpace(requiredModule))
            {
                var authorizedModules = payload.AuthorizedModules
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (!authorizedModules.Contains(requiredModule, StringComparer.OrdinalIgnoreCase))
                {
                    return ValidationResult.UnauthorizedModule(requiredModule, payload);
                }
            }

            // License is valid / Licença é válida
            return ValidationResult.Success(payload);
        }
        catch (JsonException)
        {
            return ValidationResult.Invalid("Failed to parse license data. / Falha ao analisar dados da licença.");
        }
        catch (Exception ex)
        {
            // Log the exception in a real application
            // Registrar a exceção em uma aplicação real
            return ValidationResult.Invalid($"Validation error: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<License> SaveLicenseAsync(
        Guid clientId,
        Guid productId,
        string licenseKey,
        string authorizedModules,
        DateTime expirationDate,
        string? notes = null)
    {
        var license = new License
        {
            ClientId = clientId,
            ProductId = productId,
            LicenseKey = licenseKey,
            AuthorizedModules = authorizedModules,
            ExpirationDate = expirationDate,
            IssuedAt = DateTime.UtcNow,
            Notes = notes
        };

        _dbContext.Licenses.Add(license);
        await _dbContext.SaveChangesAsync();

        return license;
    }

    /// <inheritdoc />
    public async Task<bool> RevokeLicenseAsync(Guid licenseId)
    {
        var license = await _dbContext.Licenses.FindAsync(licenseId);
        if (license == null)
        {
            return false;
        }

        license.IsRevoked = true;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<License>> GetLicensesByClientAsync(Guid clientId)
    {
        return await _dbContext.Licenses
            .Include(l => l.Product)
            .Where(l => l.ClientId == clientId)
            .OrderByDescending(l => l.IssuedAt)
            .ToListAsync();
    }
}
