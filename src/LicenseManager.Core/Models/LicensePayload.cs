namespace LicenseManager.Core.Models;

/// <summary>
/// Data transfer object containing the license payload before signing.
/// DTO contendo o payload da licença antes da assinatura.
/// </summary>
public class LicensePayload
{
    /// <summary>
    /// Unique identifier for the license.
    /// Identificador único da licença.
    /// </summary>
    public Guid LicenseId { get; set; }

    /// <summary>
    /// Client identifier.
    /// Identificador do cliente.
    /// </summary>
    public Guid ClientId { get; set; }

    /// <summary>
    /// Product identifier.
    /// Identificador do produto.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// License expiration date (UTC).
    /// Data de expiração da licença (UTC).
    /// </summary>
    public DateTime ExpirationDate { get; set; }

    /// <summary>
    /// Comma-separated list of authorized modules.
    /// Lista separada por vírgulas dos módulos autorizados.
    /// </summary>
    public string AuthorizedModules { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the license was issued (UTC).
    /// Data e hora em que a licença foi emitida (UTC).
    /// </summary>
    public DateTime IssuedAt { get; set; }
}
