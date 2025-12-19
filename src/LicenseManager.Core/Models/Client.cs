using System.ComponentModel.DataAnnotations;

namespace LicenseManager.Core.Models;

/// <summary>
/// Represents a client/customer who can receive licenses.
/// Representa um cliente que pode receber licenças.
/// </summary>
public class Client
{
    /// <summary>
    /// Unique identifier for the client.
    /// Identificador único do cliente.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Client's full name.
    /// Nome completo do cliente.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Client's email address.
    /// Endereço de e-mail do cliente.
    /// </summary>
    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Name of the client's company/organization.
    /// Nome da empresa/organização do cliente.
    /// </summary>
    [MaxLength(300)]
    public string? CompanyName { get; set; }

    /// <summary>
    /// Date and time when the client was created.
    /// Data e hora de criação do cliente.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date and time of the last update.
    /// Data e hora da última atualização.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property for licenses issued to this client.
    /// Propriedade de navegação para licenças emitidas para este cliente.
    /// </summary>
    public virtual ICollection<License> Licenses { get; set; } = new List<License>();
}
