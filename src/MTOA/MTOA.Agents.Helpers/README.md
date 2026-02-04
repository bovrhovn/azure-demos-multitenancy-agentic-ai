# MTOA.Agents.Helpers

Helper classes and factory patterns for creating and managing AI agents in multi-tenant scenarios.

## Overview

MTOA.Agents.Helpers provides utility classes for working with AI agents in multi-tenant environments. It includes factory patterns for creating agents with different AI backends (Azure OpenAI, Foundry) and managing tenant-specific configurations.

## Purpose

This project provides:
- Factory patterns for AI agent creation
- Tenant-aware agent configuration
- Support for multiple AI backends
- Abstraction over AI service providers
- Tenant information management

## Key Components

### AgentOpenAIFactory.cs
Factory for creating AI agents using Azure OpenAI:
- Creates agents with Azure OpenAI backend
- Configures tenant-specific settings
- Manages API keys and endpoints per tenant
- Provides consistent agent interfaces

### AgentFoundryAIFactory.cs
Factory for creating AI agents using Foundry AI:
- Creates agents with Foundry backend
- Tenant-specific Foundry configurations
- Alternative AI provider support
- Flexible backend switching

### TenantFactory.cs
Factory for managing tenant-specific resources:
- Creates tenant contexts
- Loads tenant configurations
- Manages tenant isolation
- Provides tenant-aware service instances

### TenantInformation.cs
Data model for tenant information:
- Tenant identifiers
- Tenant configurations
- AI backend settings
- Custom properties per tenant

## Architecture

```mermaid
graph TB
    subgraph "Application Layer"
        App[Multi-Tenant Application]
    end
    
    subgraph "MTOA.Agents.Helpers"
        TenantFactory[TenantFactory<br/>Tenant Management]
        OpenAIFactory[AgentOpenAIFactory<br/>Azure OpenAI Agents]
        FoundryFactory[AgentFoundryAIFactory<br/>Foundry AI Agents]
        TenantInfo[TenantInformation<br/>Tenant Data]
    end
    
    subgraph "AI Services"
        AzureOpenAI[Azure OpenAI<br/>Service]
        FoundryAI[Foundry AI<br/>Service]
    end
    
    subgraph "Tenant Resources"
        Tenant1[Tenant 1<br/>Config & Data]
        Tenant2[Tenant 2<br/>Config & Data]
        Tenant3[Tenant 3<br/>Config & Data]
    end
    
    App --> TenantFactory
    TenantFactory --> TenantInfo
    TenantFactory --> OpenAIFactory
    TenantFactory --> FoundryFactory
    
    OpenAIFactory --> AzureOpenAI
    FoundryFactory --> FoundryAI
    
    TenantInfo -.tenant 1.-> Tenant1
    TenantInfo -.tenant 2.-> Tenant2
    TenantInfo -.tenant 3.-> Tenant3
    
    style TenantFactory fill:#e1ffe1
    style OpenAIFactory fill:#ffe1e1
    style FoundryFactory fill:#f5e1ff
    style TenantInfo fill:#fff5e1
```

## Project Structure

```
MTOA.Agents.Helpers/
├── MTOA.Agents.Helpers.csproj
├── AgentOpenAIFactory.cs          # Azure OpenAI agent factory
├── AgentFoundryAIFactory.cs       # Foundry AI agent factory
├── TenantFactory.cs               # Tenant resource factory
└── TenantInformation.cs           # Tenant data model
```

## Usage

### Creating Tenant-Aware Azure OpenAI Agents

```csharp
// Get tenant information
var tenantInfo = new TenantInformation
{
    TenantId = "tenant-123",
    AzureOpenAIEndpoint = "https://tenant123-openai.openai.azure.com/",
    AzureOpenAIKey = "tenant-specific-key",
    DeploymentName = "gpt-4"
};

// Create agent factory
var factory = new AgentOpenAIFactory();

// Create tenant-specific agent
var agent = factory.CreateAgent(tenantInfo);

// Use agent for tenant-specific tasks
var response = await agent.ProcessRequestAsync("Generate report");
```

### Creating Foundry AI Agents

```csharp
var tenantInfo = new TenantInformation
{
    TenantId = "tenant-456",
    FoundryEndpoint = "https://foundry.example.com",
    FoundryApiKey = "tenant-foundry-key"
};

var factory = new AgentFoundryAIFactory();
var agent = factory.CreateAgent(tenantInfo);
```

### Using Tenant Factory

```csharp
var tenantFactory = new TenantFactory();

// Load tenant configuration
var tenant = await tenantFactory.GetTenantAsync("tenant-123");

// Create tenant-specific services
var agent = tenantFactory.CreateAgentForTenant(tenant);
var database = tenantFactory.GetDatabaseForTenant(tenant);
```

## Multi-Agent Patterns

This library supports several multi-agent patterns:

### 1. Tenant-Isolated Agents
Each tenant has dedicated AI agent instances with their own configurations.

### 2. Backend Flexibility
Switch between different AI backends (Azure OpenAI, Foundry) per tenant.

### 3. Configuration Isolation
Tenant-specific API keys, endpoints, and settings.

### 4. Factory Pattern
Consistent creation of agents across different backends.

## Dependencies

### Internal Projects
- **MTOA.Agents.Patterns.Shared.AzureOpenAI**: Azure OpenAI agent patterns
- **MTOA.Agents.Patterns.Shared.Foundry**: Foundry AI agent patterns
- **MTOA.Agents.Patterns.Shared.MultiAgent**: Multi-agent orchestration

### External Packages
- Azure.AI.OpenAI (for Azure OpenAI integration)
- Microsoft.Extensions.Logging (for logging)

## Design Patterns

### Factory Pattern
- Encapsulates object creation logic
- Provides consistent interfaces
- Supports multiple implementations
- Enables runtime backend selection

### Strategy Pattern
- Interchangeable AI backends
- Runtime algorithm selection
- Isolated implementation details

### Dependency Injection
- Constructor injection for dependencies
- Interface-based design
- Testability and flexibility

## Security Considerations

### API Key Management
- Store keys securely per tenant
- Use Azure Key Vault in production
- Never hardcode credentials
- Rotate keys regularly

### Tenant Isolation
- Separate configurations per tenant
- Validate tenant identity
- Prevent cross-tenant data access
- Audit tenant operations

## Testing

### Unit Testing
```csharp
[Fact]
public void AgentFactory_CreatesAgentForTenant()
{
    // Arrange
    var tenantInfo = new TenantInformation
    {
        TenantId = "test-tenant",
        AzureOpenAIEndpoint = "https://test.openai.azure.com/",
        AzureOpenAIKey = "test-key"
    };
    var factory = new AgentOpenAIFactory();
    
    // Act
    var agent = factory.CreateAgent(tenantInfo);
    
    // Assert
    Assert.NotNull(agent);
}
```

## Related Documentation
- [Agents Patterns AzureOpenAI](../MTOA.Agents.Patterns.Shared.AzureOpenAI/README.md)
- [Agents Patterns Foundry](../MTOA.Agents.Patterns.Shared.Foundry/README.md)
- [Agents Patterns MultiAgent](../MTOA.Agents.Patterns.Shared.MultiAgent/README.md)
- [Data.AI Project](../MTOA.Data.AI/README.md)
- [TenantPicker](../MTOA.TenantPicker/README.md)

## Microsoft Documentation Resources

### Multi-Tenancy
- [Multi-tenant applications in Azure](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)
- [Tenant isolation in multitenant solutions](https://learn.microsoft.com/azure/architecture/guide/multitenant/approaches/tenant-isolation-overview)
- [Identity and access management considerations](https://learn.microsoft.com/azure/architecture/guide/multitenant/considerations/identity)

### Azure OpenAI
- [Azure OpenAI Service overview](https://learn.microsoft.com/azure/ai-services/openai/overview)
- [Azure.AI.OpenAI client library](https://learn.microsoft.com/dotnet/api/overview/azure/ai.openai-readme)

### Design Patterns
- [Factory pattern](https://learn.microsoft.com/dotnet/standard/design-guidelines/factory-pattern)
- [Strategy pattern](https://learn.microsoft.com/dotnet/standard/design-guidelines/)
- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)

### Security
- [Azure Key Vault for secrets](https://learn.microsoft.com/azure/key-vault/general/overview)
- [Managed identities for Azure resources](https://learn.microsoft.com/entra/identity/managed-identities-azure-resources/overview)
