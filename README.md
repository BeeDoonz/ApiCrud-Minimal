# API CRUD MINIMAL - .NET 10

API RESTful completa com **Minimal APIs**, **Entity Framework Core 10**, **SQLite** e **Swagger**.
Projeto demonstrando padrões modernos de desenvolvimento .NET com arquitetura enxuta e boas práticas.

--- 

## Tecnologias Utilizadas

| Tecnologia | Versão | Propósito |
|------------|--------|-----------|
| **.NET** | 10.0 | Framework principal |
| **ASP.NET Core** | 10.0 | Web API e Minimal APIs |
| **Entity Framework Core** | 10.0 | ORM para acesso a dados |
| **EF Core SQLite** | 10.0 | Provider do banco SQLite |
| **EF Core Design** | 10.0 | Ferramentas de migração (CLI) |
| **Swashbuckle.AspNetCore** | Latest | Documentação Swagger/OpenAPI |

--- 

## Arquitetura do Projeto

📁 Person/

├── 📄 Program.cs              → Configuração da aplicação e DI

├── 📁 Data/
│  
└── 📄 PersonContext.cs    → DbContext com SQLite


├── 📁 Models/
│  
├── 📄 PersonModel.cs      → Entidade de domínio (com regras de negócio)
│   
└── 📄 PersonRequest.cs    → DTO para requisições (record)


├── 📁 Routes/
│  
│ ── 📄 PersonRoute.cs      → Extensão de endpoints (Minimal API pattern)
│  
├── 📄 appsettings.json        → Configurações da aplicação
│  
└── 📄 person.sqlite           → Banco de dados SQLite (gerado automaticamente)

## ⚡ Padrões Implementados

### ✅ Minimal API com Extension Methods
```csharp
// PersonRoute.cs - Organização em grupo de rotas
var route = app.MapGroup("Person");
route.MapPost("", async (...) => { ... });
route.MapGet("", async (...) => { ... });
``` 
```csharp
//Repository Pattern via DI
// Em Program.cs
builder.Services.AddScoped<PersonContext>();
``` 
``` csharp
// DTOs com Records (C# 9+)
public record PersonRequest(string name, int idade);
``` 

``` csharp
// Soft Delete (Não exclui do banco)

public void SoftDeletePerson()
{
    Name = "Desativado"; // Mantém histórico
}
``` 
``` csharp
Domain Model com Encapsulamento
public string Name { get; private set; } // Imutável externamente
public void ChanceName(string name, int idade) // Método de domínio
```

## 🛠️ Pré-requisitos
.NET SDK 10.0+<br>
Pacotes NuGet necessários (instalados via CLI ou na biblioteca NuGet Services:

## Entity Framework Core
``` csharp
// Execute no CLI (terminal da IDE)
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.0
```

## Observações Técnicas

1. GUID como chave primária: O Id é gerado automaticamente no construtor via Guid.NewGuid()<br>
2. Soft Delete: O endpoint DELETE não remove o registro do banco, apenas altera o nome para "Desativado"<br>
3. Validação nula: Os endpoints verificam existência da entidade antes de operar<br>
4. SQLite In-Memory: A connection string está hardcoded em PersonContext.cs<br>

---

# Como Fazer Pull do Diretório API CRUD Minimal

Guia completo para clonar e atualizar o repositório do projeto **API CRUD Minimal - .NET 10**.

### Passo 1: Escolher o diretório destino

```bash 
# Navegar para a pasta onde deseja armazenar o projeto
# Windows (CMD) ou PowerShell:
cd C:\Projetos 

# Linux/macOS:
cd ~/Projetos
```
### Passo 2: Clonar o repositório

```bash
git clone https://github.com/BeeDoonz/ApiCrud-Minimal.git
```

# Aplicar Migrations no banco de dados

```bash
# Instalar EF Core CLI (se não tiver)
dotnet tool install --global dotnet-ef

# Atualizar banco de dados
dotnet ef database update
```

## ❌ Solução de Problemas

### Erro: `fatal: not a git repository`

**Causa:** Você está fora do diretório do projeto.

**Solução:**

```bash
# Navegar para o diretório correto
cd /caminho/correto/ApiCrud-Minimal

# Ou clone novamente
git clone https://github.com/BeeDoonz/ApiCrud-Minimal.git
```

### Erro: `Permission denied` (Windows)

**Solução:** Execute o terminal como Administrador ou verifique permissões da pasta.

### Erro: `failed to connect to github.com`

**Soluções:**

```bash
# Verificar conexão com internet
ping github.com

# Tentar com HTTPS alternativo
git clone https://github.com/BeeDoonz/ApiCrud-Minimal.git --depth 1

# Ou configurar proxy (se necessário)
git config --global http.proxy http://proxy:porta
```

### Erro: `dotnet ef not found`

**Solução:**

```bash
# Instalar ferramenta global
dotnet tool install --global dotnet-ef

# Ou atualizar
dotnet tool update --global dotnet-ef

# Recarregar PATH
# Windows:
refreshenv
# Linux/macOS:
source ~/.bashrc
```
## 🔗 Links Úteis

- 📁 **Repositório:** https://github.com/BeeDoonz/ApiCrud-Minimal
- 📖 **Documentação .NET:** https://docs.microsoft.com/dotnet/
- 🐙 **Git Cheat Sheet:** https://git-scm.com/docs/gittutorial

---
