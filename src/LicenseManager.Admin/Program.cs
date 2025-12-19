using LicenseManager.Core.Data;
using LicenseManager.Core.Models;
using LicenseManager.Core.Services;
using LicenseManager.Core.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LicenseManager.Admin;

/// <summary>
/// Console application for license management administration.
/// Aplicativo de console para administração de gerenciamento de licenças.
/// </summary>
internal class Program
{
    private static LicenseDbContext _dbContext = null!;
    private static IRsaCryptographyService _cryptoService = null!;
    private static LicenseService _licenseService = null!;

    /// <summary>
    /// Path to the RSA private key file.
    /// Caminho para o arquivo de chave privada RSA.
    /// </summary>
    private const string PrivateKeyPath = "private_key.pem";

    /// <summary>
    /// Path to the RSA public key file.
    /// Caminho para o arquivo de chave pública RSA.
    /// </summary>
    private const string PublicKeyPath = "public_key.pem";

    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "License Manager Pro - Admin Console";

        PrintHeader();

        try
        {
            // Initialize services / Inicializa serviços
            await InitializeServicesAsync();

            // Main menu loop / Loop do menu principal
            await RunMainMenuAsync();
        }
        catch (Exception ex)
        {
            PrintError($"Fatal error: {ex.Message}");
            PrintError($"Erro fatal: {ex.Message}");
        }
        finally
        {
            // Cleanup / Limpeza
            _cryptoService?.Dispose();
            _dbContext?.Dispose();
        }
    }

    /// <summary>
    /// Initializes all required services.
    /// Inicializa todos os serviços necessários.
    /// </summary>
    private static async Task InitializeServicesAsync()
    {
        PrintInfo("Initializing database... / Inicializando banco de dados...");

        // Initialize database context / Inicializa contexto do banco de dados
        _dbContext = new LicenseDbContext();
        _dbContext.EnsureCreated();

        PrintSuccess("Database initialized. / Banco de dados inicializado.");

        // Initialize RSA cryptography service / Inicializa serviço de criptografia RSA
        PrintInfo("Loading cryptographic keys... / Carregando chaves criptográficas...");

        if (File.Exists(PrivateKeyPath))
        {
            var privateKey = await File.ReadAllTextAsync(PrivateKeyPath);
            _cryptoService = new RsaCryptographyService(privateKey);
            PrintSuccess("Keys loaded from files. / Chaves carregadas dos arquivos.");
        }
        else
        {
            PrintWarning("No existing keys found. Generating new RSA key pair...");
            PrintWarning("Nenhuma chave existente encontrada. Gerando novo par de chaves RSA...");

            _cryptoService = new RsaCryptographyService();

            // Save keys to files / Salva chaves em arquivos
            await File.WriteAllTextAsync(PrivateKeyPath, _cryptoService.ExportPrivateKey());
            await File.WriteAllTextAsync(PublicKeyPath, _cryptoService.ExportPublicKey());

            PrintSuccess("New key pair generated and saved. / Novo par de chaves gerado e salvo.");
            PrintWarning($"IMPORTANT: Keep '{PrivateKeyPath}' secure! / IMPORTANTE: Mantenha '{PrivateKeyPath}' seguro!");
        }

        // Initialize license service / Inicializa serviço de licenças
        _licenseService = new LicenseService(_dbContext, _cryptoService);

        PrintSuccess("All services initialized. / Todos os serviços inicializados.\n");
    }

    /// <summary>
    /// Runs the main menu loop.
    /// Executa o loop do menu principal.
    /// </summary>
    private static async Task RunMainMenuAsync()
    {
        while (true)
        {
            PrintMenu();

            var choice = Console.ReadLine()?.Trim();

            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await RegisterClientAsync();
                        break;
                    case "2":
                        await RegisterProductAsync();
                        break;
                    case "3":
                        await GenerateLicenseAsync();
                        break;
                    case "4":
                        await ValidateLicenseAsync();
                        break;
                    case "5":
                        await ListClientsAsync();
                        break;
                    case "6":
                        await ListProductsAsync();
                        break;
                    case "7":
                        await ListLicensesAsync();
                        break;
                    case "8":
                        RunDemoScenario();
                        break;
                    case "0":
                        PrintInfo("Goodbye! / Até logo!");
                        return;
                    default:
                        PrintWarning("Invalid option. Please try again. / Opção inválida. Tente novamente.");
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintError($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to continue... / Pressione qualquer tecla para continuar...");
            Console.ReadKey(true);
            Console.Clear();
            PrintHeader();
        }
    }

    /// <summary>
    /// Registers a new client.
    /// Cadastra um novo cliente.
    /// </summary>
    private static async Task RegisterClientAsync()
    {
        PrintSection("Register New Client / Cadastrar Novo Cliente");

        Console.Write("Client name / Nome do cliente: ");
        var name = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Company name (optional) / Nome da empresa (opcional): ");
        var companyName = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
        {
            PrintError("Name and email are required. / Nome e email são obrigatórios.");
            return;
        }

        // Check if email already exists / Verifica se o email já existe
        if (await _dbContext.Clients.AnyAsync(c => c.Email == email))
        {
            PrintError("A client with this email already exists. / Um cliente com este email já existe.");
            return;
        }

        var client = new Client
        {
            Name = name,
            Email = email,
            CompanyName = string.IsNullOrWhiteSpace(companyName) ? null : companyName
        };

        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync();

        PrintSuccess($"Client registered successfully! / Cliente cadastrado com sucesso!");
        PrintInfo($"Client ID: {client.Id}");
    }

    /// <summary>
    /// Registers a new product.
    /// Cadastra um novo produto.
    /// </summary>
    private static async Task RegisterProductAsync()
    {
        PrintSection("Register New Product / Cadastrar Novo Produto");

        Console.Write("Product name / Nome do produto: ");
        var name = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Description (optional) / Descrição (opcional): ");
        var description = Console.ReadLine()?.Trim();

        Console.Write("Available modules (comma-separated, e.g., Basic,Pro,Enterprise): ");
        Console.Write("Módulos disponíveis (separados por vírgula, ex: Basic,Pro,Enterprise): ");
        var modules = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            PrintError("Product name is required. / Nome do produto é obrigatório.");
            return;
        }

        // Check if product already exists / Verifica se o produto já existe
        if (await _dbContext.Products.AnyAsync(p => p.Name == name))
        {
            PrintError("A product with this name already exists. / Um produto com este nome já existe.");
            return;
        }

        var product = new Product
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(description) ? null : description,
            AvailableModules = modules
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        PrintSuccess($"Product registered successfully! / Produto cadastrado com sucesso!");
        PrintInfo($"Product ID: {product.Id}");
    }

    /// <summary>
    /// Generates a new license.
    /// Gera uma nova licença.
    /// </summary>
    private static async Task GenerateLicenseAsync()
    {
        PrintSection("Generate New License / Gerar Nova Licença");

        // List available clients / Lista clientes disponíveis
        var clients = await _dbContext.Clients.ToListAsync();
        if (!clients.Any())
        {
            PrintWarning("No clients registered. Please register a client first.");
            PrintWarning("Nenhum cliente cadastrado. Por favor, cadastre um cliente primeiro.");
            return;
        }

        Console.WriteLine("\nAvailable Clients / Clientes Disponíveis:");
        foreach (var c in clients)
        {
            Console.WriteLine($"  [{c.Id}] {c.Name} ({c.Email})");
        }

        Console.Write("\nClient ID: ");
        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out var clientId))
        {
            PrintError("Invalid Client ID. / ID de Cliente inválido.");
            return;
        }

        // List available products / Lista produtos disponíveis
        var products = await _dbContext.Products.Where(p => p.IsActive).ToListAsync();
        if (!products.Any())
        {
            PrintWarning("No products registered. Please register a product first.");
            PrintWarning("Nenhum produto cadastrado. Por favor, cadastre um produto primeiro.");
            return;
        }

        Console.WriteLine("\nAvailable Products / Produtos Disponíveis:");
        foreach (var p in products)
        {
            Console.WriteLine($"  [{p.Id}] {p.Name} (Modules: {p.AvailableModules})");
        }

        Console.Write("\nProduct ID: ");
        if (!Guid.TryParse(Console.ReadLine()?.Trim(), out var productId))
        {
            PrintError("Invalid Product ID. / ID de Produto inválido.");
            return;
        }

        var product = products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            PrintError("Product not found. / Produto não encontrado.");
            return;
        }

        Console.Write($"Authorized modules (available: {product.AvailableModules}): ");
        Console.Write($"Módulos autorizados (disponíveis: {product.AvailableModules}): ");
        var authorizedModules = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("License duration in days / Duração da licença em dias (default 365): ");
        var daysInput = Console.ReadLine()?.Trim();
        var days = int.TryParse(daysInput, out var d) ? d : 365;

        var expirationDate = DateTime.UtcNow.AddDays(days);

        Console.Write("Notes (optional) / Notas (opcional): ");
        var notes = Console.ReadLine()?.Trim();

        // Generate and save license / Gera e salva licença
        var licenseKey = await _licenseService.GenerateLicenseAsync(
            clientId, productId, authorizedModules, expirationDate);

        await _licenseService.SaveLicenseAsync(
            clientId, productId, licenseKey, authorizedModules, expirationDate, notes);

        PrintSuccess("\nLicense generated successfully! / Licença gerada com sucesso!");
        PrintSection("License Key / Chave de Licença");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(licenseKey);
        Console.ResetColor();
        PrintInfo($"\nExpires: {expirationDate:yyyy-MM-dd} / Expira: {expirationDate:dd/MM/yyyy}");
    }

    /// <summary>
    /// Validates a license key.
    /// Valida uma chave de licença.
    /// </summary>
    private static async Task ValidateLicenseAsync()
    {
        PrintSection("Validate License / Validar Licença");

        Console.Write("Enter license key / Digite a chave de licença: ");
        var licenseKey = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Module to validate (optional) / Módulo para validar (opcional): ");
        var module = Console.ReadLine()?.Trim();

        var result = _licenseService.ValidateLicense(
            licenseKey,
            string.IsNullOrWhiteSpace(module) ? null : module);

        Console.WriteLine();

        switch (result.Status)
        {
            case ValidationStatus.Valid:
                PrintSuccess("✓ LICENSE VALID / LICENÇA VÁLIDA");
                break;
            case ValidationStatus.Expired:
                PrintWarning("⚠ LICENSE EXPIRED / LICENÇA EXPIRADA");
                break;
            case ValidationStatus.Invalid:
                PrintError("✗ LICENSE INVALID / LICENÇA INVÁLIDA");
                break;
            case ValidationStatus.UnauthorizedModule:
                PrintError("✗ UNAUTHORIZED MODULE / MÓDULO NÃO AUTORIZADO");
                break;
            case ValidationStatus.Revoked:
                PrintError("✗ LICENSE REVOKED / LICENÇA REVOGADA");
                break;
        }

        Console.WriteLine($"\nMessage: {result.Message}");

        if (result.ExpirationDate.HasValue)
        {
            Console.WriteLine($"Expiration: {result.ExpirationDate:yyyy-MM-dd}");
        }

        if (result.AuthorizedModules != null && result.AuthorizedModules.Length > 0)
        {
            Console.WriteLine($"Authorized Modules: {string.Join(", ", result.AuthorizedModules)}");
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// Lists all registered clients.
    /// Lista todos os clientes cadastrados.
    /// </summary>
    private static async Task ListClientsAsync()
    {
        PrintSection("Registered Clients / Clientes Cadastrados");

        var clients = await _dbContext.Clients
            .Include(c => c.Licenses)
            .OrderBy(c => c.Name)
            .ToListAsync();

        if (!clients.Any())
        {
            PrintInfo("No clients registered. / Nenhum cliente cadastrado.");
            return;
        }

        Console.WriteLine($"{"ID",-38} {"Name",-25} {"Email",-30} {"Licenses",-8}");
        Console.WriteLine(new string('-', 105));

        foreach (var client in clients)
        {
            Console.WriteLine($"{client.Id,-38} {client.Name,-25} {client.Email,-30} {client.Licenses.Count,-8}");
        }

        Console.WriteLine($"\nTotal: {clients.Count} client(s)");
    }

    /// <summary>
    /// Lists all registered products.
    /// Lista todos os produtos cadastrados.
    /// </summary>
    private static async Task ListProductsAsync()
    {
        PrintSection("Registered Products / Produtos Cadastrados");

        var products = await _dbContext.Products
            .OrderBy(p => p.Name)
            .ToListAsync();

        if (!products.Any())
        {
            PrintInfo("No products registered. / Nenhum produto cadastrado.");
            return;
        }

        Console.WriteLine($"{"ID",-38} {"Name",-25} {"Modules",-40} {"Active",-8}");
        Console.WriteLine(new string('-', 115));

        foreach (var product in products)
        {
            var status = product.IsActive ? "Yes" : "No";
            Console.WriteLine($"{product.Id,-38} {product.Name,-25} {product.AvailableModules,-40} {status,-8}");
        }

        Console.WriteLine($"\nTotal: {products.Count} product(s)");
    }

    /// <summary>
    /// Lists all issued licenses.
    /// Lista todas as licenças emitidas.
    /// </summary>
    private static async Task ListLicensesAsync()
    {
        PrintSection("Issued Licenses / Licenças Emitidas");

        var licenses = await _dbContext.Licenses
            .Include(l => l.Client)
            .Include(l => l.Product)
            .OrderByDescending(l => l.IssuedAt)
            .ToListAsync();

        if (!licenses.Any())
        {
            PrintInfo("No licenses issued. / Nenhuma licença emitida.");
            return;
        }

        foreach (var license in licenses)
        {
            var status = license.IsRevoked ? "[REVOKED]" :
                         license.ExpirationDate < DateTime.UtcNow ? "[EXPIRED]" : "[ACTIVE]";

            var statusColor = license.IsRevoked ? ConsoleColor.Red :
                              license.ExpirationDate < DateTime.UtcNow ? ConsoleColor.Yellow : ConsoleColor.Green;

            Console.ForegroundColor = statusColor;
            Console.Write(status);
            Console.ResetColor();

            Console.WriteLine($" {license.Client?.Name ?? "N/A"} - {license.Product?.Name ?? "N/A"}");
            Console.WriteLine($"  ID: {license.Id}");
            Console.WriteLine($"  Modules: {license.AuthorizedModules}");
            Console.WriteLine($"  Expires: {license.ExpirationDate:yyyy-MM-dd}");
            Console.WriteLine($"  Issued: {license.IssuedAt:yyyy-MM-dd HH:mm}");
            Console.WriteLine();
        }

        Console.WriteLine($"Total: {licenses.Count} license(s)");
    }

    /// <summary>
    /// Runs a demonstration scenario.
    /// Executa um cenário de demonstração.
    /// </summary>
    private static void RunDemoScenario()
    {
        PrintSection("Demo Scenario / Cenário de Demonstração");

        PrintInfo("Creating demo license for validation tests...");
        PrintInfo("Criando licença demo para testes de validação...\n");

        // Create a valid test license / Cria uma licença de teste válida
        var payload = new LicensePayload
        {
            LicenseId = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ExpirationDate = DateTime.UtcNow.AddDays(30),
            AuthorizedModules = "Basic,Pro",
            IssuedAt = DateTime.UtcNow
        };

        var payloadJson = System.Text.Json.JsonSerializer.Serialize(payload);
        var payloadBytes = System.Text.Encoding.UTF8.GetBytes(payloadJson);
        var signature = _cryptoService.SignData(payloadBytes);

        var validLicense = $"{Convert.ToBase64String(payloadBytes)}.{Convert.ToBase64String(signature)}";

        Console.WriteLine("1. VALID LICENSE TEST / TESTE DE LICENÇA VÁLIDA");
        Console.WriteLine($"   License: {validLicense[..50]}...");
        var result1 = _licenseService.ValidateLicense(validLicense);
        Console.ForegroundColor = result1.IsValid ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"   Result: {result1.Status} - {result1.Message}");
        Console.ResetColor();

        Console.WriteLine("\n2. MODULE CHECK TEST / TESTE DE VERIFICAÇÃO DE MÓDULO");
        var result2 = _licenseService.ValidateLicense(validLicense, "Pro");
        Console.ForegroundColor = result2.IsValid ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"   Check 'Pro' module: {result2.Status}");
        Console.ResetColor();

        var result3 = _licenseService.ValidateLicense(validLicense, "Enterprise");
        Console.ForegroundColor = result3.IsValid ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"   Check 'Enterprise' module: {result3.Status}");
        Console.ResetColor();

        Console.WriteLine("\n3. EXPIRED LICENSE TEST / TESTE DE LICENÇA EXPIRADA");
        var expiredPayload = new LicensePayload
        {
            LicenseId = Guid.NewGuid(),
            ClientId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ExpirationDate = DateTime.UtcNow.AddDays(-1), // Expired yesterday / Expirou ontem
            AuthorizedModules = "Basic",
            IssuedAt = DateTime.UtcNow.AddDays(-30)
        };

        var expiredJson = System.Text.Json.JsonSerializer.Serialize(expiredPayload);
        var expiredBytes = System.Text.Encoding.UTF8.GetBytes(expiredJson);
        var expiredSig = _cryptoService.SignData(expiredBytes);
        var expiredLicense = $"{Convert.ToBase64String(expiredBytes)}.{Convert.ToBase64String(expiredSig)}";

        var result4 = _licenseService.ValidateLicense(expiredLicense);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"   Result: {result4.Status} - {result4.Message}");
        Console.ResetColor();

        Console.WriteLine("\n4. TAMPERED LICENSE TEST / TESTE DE LICENÇA ADULTERADA");
        var tamperedLicense = validLicense[..^10] + "TAMPERED!!";
        var result5 = _licenseService.ValidateLicense(tamperedLicense);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"   Result: {result5.Status} - {result5.Message}");
        Console.ResetColor();

        PrintSuccess("\nDemo completed! / Demonstração concluída!");
    }

    #region Console Helpers / Auxiliares de Console

    private static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║           LICENSE MANAGER PRO - Admin Console                ║
║           GERENCIADOR DE LICENÇAS PRO - Console Admin        ║
╚══════════════════════════════════════════════════════════════╝
");
        Console.ResetColor();
    }

    private static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(@"
┌──────────────────────────────────────────────────────────────┐
│                    MAIN MENU / MENU PRINCIPAL                │
├──────────────────────────────────────────────────────────────┤
│  1. Register Client / Cadastrar Cliente                      │
│  2. Register Product / Cadastrar Produto                     │
│  3. Generate License / Gerar Licença                         │
│  4. Validate License / Validar Licença                       │
│  5. List Clients / Listar Clientes                           │
│  6. List Products / Listar Produtos                          │
│  7. List Licenses / Listar Licenças                          │
│  8. Run Demo / Executar Demo                                 │
│  0. Exit / Sair                                              │
└──────────────────────────────────────────────────────────────┘
");
        Console.ResetColor();
        Console.Write("Select option / Selecione opção: ");
    }

    private static void PrintSection(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n══════ {title} ══════\n");
        Console.ResetColor();
    }

    private static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ {message}");
        Console.ResetColor();
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"✗ {message}");
        Console.ResetColor();
    }

    private static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"⚠ {message}");
        Console.ResetColor();
    }

    private static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"ℹ {message}");
        Console.ResetColor();
    }

    #endregion
}
