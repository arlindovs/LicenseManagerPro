using LicenseManager.Core.Models;

namespace LicenseManager.Core.Services.Interfaces;

/// <summary>
/// Interface for license generation and validation operations.
/// Interface para operações de geração e validação de licenças.
/// </summary>
public interface ILicenseService
{
    /// <summary>
    /// Generates a new signed license key.
    /// Gera uma nova chave de licença assinada.
    /// </summary>
    /// <param name="clientId">Client identifier. / Identificador do cliente.</param>
    /// <param name="productId">Product identifier. / Identificador do produto.</param>
    /// <param name="authorizedModules">Comma-separated list of authorized modules. / Lista de módulos autorizados separados por vírgula.</param>
    /// <param name="expirationDate">License expiration date. / Data de expiração da licença.</param>
    /// <returns>Base64-encoded signed license key. / Chave de licença assinada codificada em Base64.</returns>
    Task<string> GenerateLicenseAsync(
        Guid clientId,
        Guid productId,
        string authorizedModules,
        DateTime expirationDate);

    /// <summary>
    /// Validates a license key.
    /// Valida uma chave de licença.
    /// </summary>
    /// <param name="licenseKey">Base64-encoded license key. / Chave de licença codificada em Base64.</param>
    /// <param name="requiredModule">Optional module to check authorization for. / Módulo opcional para verificar autorização.</param>
    /// <returns>Validation result. / Resultado da validação.</returns>
    ValidationResult ValidateLicense(string licenseKey, string? requiredModule = null);

    /// <summary>
    /// Saves a generated license to the database.
    /// Salva uma licença gerada no banco de dados.
    /// </summary>
    /// <param name="clientId">Client identifier. / Identificador do cliente.</param>
    /// <param name="productId">Product identifier. / Identificador do produto.</param>
    /// <param name="licenseKey">Generated license key. / Chave de licença gerada.</param>
    /// <param name="authorizedModules">Authorized modules. / Módulos autorizados.</param>
    /// <param name="expirationDate">Expiration date. / Data de expiração.</param>
    /// <param name="notes">Optional notes. / Notas opcionais.</param>
    /// <returns>Saved license entity. / Entidade de licença salva.</returns>
    Task<License> SaveLicenseAsync(
        Guid clientId,
        Guid productId,
        string licenseKey,
        string authorizedModules,
        DateTime expirationDate,
        string? notes = null);

    /// <summary>
    /// Revokes a license by its ID.
    /// Revoga uma licença pelo seu ID.
    /// </summary>
    /// <param name="licenseId">License identifier. / Identificador da licença.</param>
    /// <returns>True if revocation was successful. / Verdadeiro se a revogação foi bem-sucedida.</returns>
    Task<bool> RevokeLicenseAsync(Guid licenseId);

    /// <summary>
    /// Gets all licenses for a client.
    /// Obtém todas as licenças de um cliente.
    /// </summary>
    /// <param name="clientId">Client identifier. / Identificador do cliente.</param>
    /// <returns>List of licenses. / Lista de licenças.</returns>
    Task<IEnumerable<License>> GetLicensesByClientAsync(Guid clientId);
}
