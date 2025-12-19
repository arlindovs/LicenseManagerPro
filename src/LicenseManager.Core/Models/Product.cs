using System.ComponentModel.DataAnnotations;

namespace LicenseManager.Core.Models;

/// <summary>
/// Represents a product that can be licensed.
/// Representa um produto que pode ser licenciado.
/// </summary>
public class Product
{
    /// <summary>
    /// Unique identifier for the product.
    /// Identificador único do produto.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Product name.
    /// Nome do produto.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description.
    /// Descrição do produto.
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Comma-separated list of available modules for this product.
    /// Lista separada por vírgulas dos módulos disponíveis para este produto.
    /// Example: "Basic,Pro,Enterprise,Reporting,API"
    /// </summary>
    [MaxLength(500)]
    public string AvailableModules { get; set; } = string.Empty;

    /// <summary>
    /// Whether the product is currently active.
    /// Se o produto está atualmente ativo.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time when the product was created.
    /// Data e hora de criação do produto.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for licenses issued for this product.
    /// Propriedade de navegação para licenças emitidas para este produto.
    /// </summary>
    public virtual ICollection<License> Licenses { get; set; } = new List<License>();

    /// <summary>
    /// Gets the list of available modules as an array.
    /// Obtém a lista de módulos disponíveis como um array.
    /// </summary>
    public string[] GetModulesArray() =>
        string.IsNullOrWhiteSpace(AvailableModules)
            ? Array.Empty<string>()
            : AvailableModules.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
