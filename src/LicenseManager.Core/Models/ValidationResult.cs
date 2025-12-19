namespace LicenseManager.Core.Models;

/// <summary>
/// Enumeration of possible license validation statuses.
/// Enumeração dos possíveis status de validação de licença.
/// </summary>
public enum ValidationStatus
{
    /// <summary>
    /// License is valid and active.
    /// Licença é válida e ativa.
    /// </summary>
    Valid,

    /// <summary>
    /// License has expired.
    /// Licença expirou.
    /// </summary>
    Expired,

    /// <summary>
    /// License signature is invalid or license was tampered.
    /// Assinatura da licença é inválida ou a licença foi adulterada.
    /// </summary>
    Invalid,

    /// <summary>
    /// The requested module is not authorized in this license.
    /// O módulo solicitado não está autorizado nesta licença.
    /// </summary>
    UnauthorizedModule,

    /// <summary>
    /// License has been revoked.
    /// Licença foi revogada.
    /// </summary>
    Revoked
}

/// <summary>
/// Result of a license validation operation.
/// Resultado de uma operação de validação de licença.
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// Whether the license is valid for the requested operation.
    /// Se a licença é válida para a operação solicitada.
    /// </summary>
    public bool IsValid => Status == ValidationStatus.Valid;

    /// <summary>
    /// The validation status.
    /// O status da validação.
    /// </summary>
    public ValidationStatus Status { get; set; }

    /// <summary>
    /// Human-readable message describing the validation result.
    /// Mensagem legível descrevendo o resultado da validação.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// License expiration date (if available).
    /// Data de expiração da licença (se disponível).
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Client ID from the license (if valid signature).
    /// ID do cliente da licença (se a assinatura for válida).
    /// </summary>
    public Guid? ClientId { get; set; }

    /// <summary>
    /// Product ID from the license (if valid signature).
    /// ID do produto da licença (se a assinatura for válida).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// List of authorized modules (if valid signature).
    /// Lista de módulos autorizados (se a assinatura for válida).
    /// </summary>
    public string[]? AuthorizedModules { get; set; }

    /// <summary>
    /// Creates a successful validation result.
    /// Cria um resultado de validação bem-sucedido.
    /// </summary>
    public static ValidationResult Success(LicensePayload payload) => new()
    {
        Status = ValidationStatus.Valid,
        Message = "License is valid. / Licença é válida.",
        ExpirationDate = payload.ExpirationDate,
        ClientId = payload.ClientId,
        ProductId = payload.ProductId,
        AuthorizedModules = payload.AuthorizedModules
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    };

    /// <summary>
    /// Creates an expired validation result.
    /// Cria um resultado de validação expirada.
    /// </summary>
    public static ValidationResult Expired(LicensePayload payload) => new()
    {
        Status = ValidationStatus.Expired,
        Message = $"License expired on {payload.ExpirationDate:yyyy-MM-dd}. / Licença expirou em {payload.ExpirationDate:dd/MM/yyyy}.",
        ExpirationDate = payload.ExpirationDate,
        ClientId = payload.ClientId,
        ProductId = payload.ProductId
    };

    /// <summary>
    /// Creates an invalid license result.
    /// Cria um resultado de licença inválida.
    /// </summary>
    public static ValidationResult Invalid(string reason = "Invalid license signature or format.") => new()
    {
        Status = ValidationStatus.Invalid,
        Message = $"{reason} / Assinatura ou formato de licença inválido."
    };

    /// <summary>
    /// Creates an unauthorized module result.
    /// Cria um resultado de módulo não autorizado.
    /// </summary>
    public static ValidationResult UnauthorizedModule(string moduleName, LicensePayload payload) => new()
    {
        Status = ValidationStatus.UnauthorizedModule,
        Message = $"Module '{moduleName}' is not authorized. / Módulo '{moduleName}' não está autorizado.",
        ExpirationDate = payload.ExpirationDate,
        ClientId = payload.ClientId,
        ProductId = payload.ProductId,
        AuthorizedModules = payload.AuthorizedModules
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    };

    /// <summary>
    /// Creates a revoked license result.
    /// Cria um resultado de licença revogada.
    /// </summary>
    public static ValidationResult RevokedLicense() => new()
    {
        Status = ValidationStatus.Revoked,
        Message = "License has been revoked. / Licença foi revogada."
    };
}
