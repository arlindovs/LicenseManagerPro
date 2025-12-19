# License Manager Pro

Sistema completo de **Gerenciamento de Licenças Local** desenvolvido em C# .NET 8 com criptografia RSA e persistência SQLite.

A complete **Local License Management System** built with C# .NET 8, RSA cryptography, and SQLite persistence.

## 🏗️ Architecture / Arquitetura

```
LicenseManagerPro/
├── LicenseManagerPro.sln
├── README.md
└── src/
    ├── LicenseManager.Core/          # Class Library
    │   ├── Data/
    │   │   └── LicenseDbContext.cs   # EF Core + SQLite
    │   ├── Models/
    │   │   ├── Client.cs
    │   │   ├── Product.cs
    │   │   ├── License.cs
    │   │   ├── LicensePayload.cs
    │   │   └── ValidationResult.cs
    │   └── Services/
    │       ├── Interfaces/
    │       │   ├── IRsaCryptographyService.cs
    │       │   └── ILicenseService.cs
    │       ├── RsaCryptographyService.cs
    │       └── LicenseService.cs
    └── LicenseManager.Admin/          # Console App
        └── Program.cs
```

## 🔐 Security Features / Recursos de Segurança

- **RSA-2048** digital signatures for license integrity
- **SHA-256** hashing algorithm for signature verification
- Tamper-proof license keys (Base64 encoded payload + signature)
- Secure key storage with PEM format export/import

## 📋 Prerequisites / Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## 🚀 Getting Started / Começando

### Build the Solution / Compilar a Solução

```bash
cd d:\PROJETOS_DEV\LicenseManagerPro
dotnet restore
dotnet build
```

### Run the Admin Console / Executar o Console Admin

```bash
cd src/LicenseManager.Admin
dotnet run
```

## 📖 Usage / Uso

### 1. Register a Client / Cadastrar Cliente

```
Select option: 1
Client name: Acme Corporation
Email: license@acme.com
Company name: Acme Corp
```

### 2. Register a Product / Cadastrar Produto

```
Select option: 2
Product name: MyApp Pro
Description: Professional application suite
Available modules: Basic,Pro,Enterprise,API
```

### 3. Generate a License / Gerar Licença

```
Select option: 3
Client ID: <select from list>
Product ID: <select from list>
Authorized modules: Basic,Pro
License duration in days: 365
```

### 4. Validate a License / Validar Licença

```
Select option: 4
Enter license key: <paste Base64 license key>
Module to validate: Pro
```

## 🔑 License Key Format / Formato da Chave de Licença

```
Base64(Payload).Base64(RSA-SHA256 Signature)
```

The payload contains:
- License ID
- Client ID  
- Product ID
- Expiration Date (UTC)
- Authorized Modules
- Issue Date (UTC)

## 📊 Validation Results / Resultados de Validação

| Status | Description (EN) | Descrição (PT) |
|--------|------------------|----------------|
| `Valid` | License is valid and active | Licença válida e ativa |
| `Expired` | License has expired | Licença expirada |
| `Invalid` | Signature verification failed | Verificação de assinatura falhou |
| `UnauthorizedModule` | Module not in license | Módulo não autorizado |
| `Revoked` | License was revoked | Licença revogada |

## 🧪 Demo Mode / Modo Demo

Run option **8** in the admin console to execute automated validation tests demonstrating:
- Valid license verification
- Module authorization checks
- Expired license detection
- Tampered license rejection

## 📁 Generated Files / Arquivos Gerados

| File | Description |
|------|-------------|
| `licenses.db` | SQLite database with clients, products, and licenses |
| `private_key.pem` | RSA private key (KEEP SECURE!) |
| `public_key.pem` | RSA public key (distribute to clients) |

> ⚠️ **IMPORTANT**: Never share `private_key.pem`! Keep it in a secure location.
>
> ⚠️ **IMPORTANTE**: Nunca compartilhe `private_key.pem`! Mantenha em local seguro.

## 🏛️ Design Patterns / Padrões de Design

- **SOLID Principles** - Single Responsibility, Interface Segregation
- **Repository Pattern** - EF Core DbContext abstraction
- **Factory Pattern** - ValidationResult static factory methods
- **Dependency Injection Ready** - Interface-based services

## 📜 License

MIT License - See [LICENSE](LICENSE) for details.
