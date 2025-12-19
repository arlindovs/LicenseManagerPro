using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LicenseManager.Core.Models;

/// <summary>
/// Represents an issued license for a client-product combination.
/// Representa uma licença emitida para uma combinação cliente-produto.
/// </summary>
public class License
{
    /// <summary>
    /// Unique identifier for the license.
    /// Identificador único da licença.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Foreign key to the client.
    /// Chave estrangeira para o cliente.
    /// </summary>
    [Required]
    public Guid ClientId { get; set; }

    /// <summary>
    /// Foreign key to the product.
    /// Chave estrangeira para o produto.
    /// </summary>
    [Required]
    public Guid ProductId { get; set; }

    /// <summary>
    /// The signed license key (Base64 encoded).
    /// A chave de licença assinada (codificada em Base64).
    /// </summary>
    [Required]
    public string LicenseKey { get; set; } = string.Empty;

    /// <summary>
    /// Comma-separated list of authorized modules for this license.
    /// Lista separada por vírgulas dos módulos autorizados para esta licença.
    /// </summary>
    [MaxLength(500)]
    public string AuthorizedModules { get; set; } = string.Empty;

    /// <summary>
    /// License expiration date.
    /// Data de expiração da licença.
    /// </summary>
    [Required]
    public DateTime ExpirationDate { get; set; }

    /// <summary>
    /// Date and time when the license was issued.
    /// Data e hora em que a licença foi emitida.
    /// </summary>
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Whether the license has been revoked.
    /// Se a licença foi revogada.
    /// </summary>
    public bool IsRevoked { get; set; } = false;

    /// <summary>
    /// Optional notes about the license.
    /// Notas opcionais sobre a licença.
    /// </summary>
    [MaxLength(1000)]
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property for the client.
    /// Propriedade de navegação para o cliente.
    /// </summary>
    [ForeignKey(nameof(ClientId))]
    public virtual Client? Client { get; set; }

    /// <summary>
    /// Navigation property for the product.
    /// Propriedade de navegação para o produto.
    /// </summary>
    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }

    /// <summary>
    /// Gets the list of authorized modules as an array.
    /// Obtém a lista de módulos autorizados como um array.
    /// </summary>
    public string[] GetModulesArray() =>
        string.IsNullOrWhiteSpace(AuthorizedModules)
            ? Array.Empty<string>()
            : AuthorizedModules.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>
    /// Checks if a specific module is authorized.
    /// Verifica se um módulo específico está autorizado.
    /// </summary>
    public bool HasModule(string moduleName) =>
        GetModulesArray().Contains(moduleName, StringComparer.OrdinalIgnoreCase);
}
