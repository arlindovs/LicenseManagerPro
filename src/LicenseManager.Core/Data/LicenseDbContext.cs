using LicenseManager.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseManager.Core.Data;

/// <summary>
/// Entity Framework Core DbContext for license management.
/// DbContext do Entity Framework Core para gerenciamento de licenças.
/// </summary>
public class LicenseDbContext : DbContext
{
    /// <summary>
    /// Database path for SQLite.
    /// Caminho do banco de dados SQLite.
    /// </summary>
    private readonly string _dbPath;

    /// <summary>
    /// Clients registered in the system.
    /// Clientes cadastrados no sistema.
    /// </summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>
    /// Products available for licensing.
    /// Produtos disponíveis para licenciamento.
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// Issued licenses.
    /// Licenças emitidas.
    /// </summary>
    public DbSet<License> Licenses => Set<License>();

    /// <summary>
    /// Creates a new instance of the context with default database path.
    /// Cria uma nova instância do contexto com caminho padrão do banco.
    /// </summary>
    public LicenseDbContext()
    {
        // Store database in the application directory
        // Armazena o banco de dados no diretório da aplicação
        var appPath = AppDomain.CurrentDomain.BaseDirectory;
        _dbPath = Path.Combine(appPath, "licenses.db");
    }

    /// <summary>
    /// Creates a new instance of the context with custom options.
    /// Cria uma nova instância do contexto com opções personalizadas.
    /// </summary>
    public LicenseDbContext(DbContextOptions<LicenseDbContext> options)
        : base(options)
    {
        _dbPath = "licenses.db";
    }

    /// <summary>
    /// Creates a new instance with a custom database path.
    /// Cria uma nova instância com um caminho de banco personalizado.
    /// </summary>
    public LicenseDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    /// <summary>
    /// Configures the database connection.
    /// Configura a conexão com o banco de dados.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={_dbPath}");
        }
    }

    /// <summary>
    /// Configures entity relationships and constraints using Fluent API.
    /// Configura relacionamentos e restrições usando Fluent API.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client configuration
        // Configuração do Cliente
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.CompanyName).HasMaxLength(300);
        });

        // Product configuration
        // Configuração do Produto
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.AvailableModules).HasMaxLength(500);
        });

        // License configuration
        // Configuração da Licença
        modelBuilder.Entity<License>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LicenseKey).IsRequired();
            entity.Property(e => e.AuthorizedModules).HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1000);

            // Relationships / Relacionamentos
            entity.HasOne(e => e.Client)
                .WithMany(c => c.Licenses)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                .WithMany(p => p.Licenses)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index for faster lookups / Índice para buscas mais rápidas
            entity.HasIndex(e => e.ClientId);
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => e.ExpirationDate);
        });
    }

    /// <summary>
    /// Ensures the database is created.
    /// Garante que o banco de dados seja criado.
    /// </summary>
    public void EnsureCreated()
    {
        Database.EnsureCreated();
    }
}
