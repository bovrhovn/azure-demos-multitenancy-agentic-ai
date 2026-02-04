# MTOA.Agents.Patterns.Shared.Foundry

Shared patterns and implementations for Foundry AI-based agents in multi-tenant scenarios.

## Overview

This project provides reusable patterns and base implementations for creating AI agents using Foundry AI services. It offers an alternative AI backend to Azure OpenAI, supporting multiple AI provider strategies in multi-tenant environments.

## Purpose

This library provides:
- Base classes for Foundry AI agents
- Common agent patterns for Foundry backend
- Integration with Foundry AI services
- Multi-tenant Foundry configurations
- Foundry-specific utilities and helpers

## Architecture

```mermaid
graph TB
    subgraph "Application Layer"
        App[Multi-Tenant Application]
    end
    
    subgraph "Agent Helpers"
        Factory[AgentFoundryAIFactory]
    end
    
    subgraph "MTOA.Agents.Patterns.Shared.Foundry"
        BaseAgent[Base Foundry Agent]
        Patterns[Foundry Patterns]
        Integration[Foundry Integration]
        Utils[Utilities]
    end
    
    subgraph "AI Services"
        FoundryAI[Foundry AI<br/>Service]
    end
    
    App --> Factory
    Factory --> BaseAgent
    BaseAgent --> Patterns
    Patterns --> Integration
    Integration --> Utils
    Utils --> FoundryAI
    
    style BaseAgent fill:#e1ffe1
    style Patterns fill:#ffe1e1
    style Integration fill:#f5e1ff
    style FoundryAI fill:#fff5e1
```

## Features

- **Foundry Integration**: Native integration with Foundry AI services
- **Multi-Backend Support**: Alternative to Azure OpenAI
- **Tenant Isolation**: Separate Foundry configurations per tenant
- **Unified Interface**: Consistent API across AI backends
- **Pattern Reusability**: Shared patterns with Azure OpenAI agents

## Common Patterns

### 1. Foundry Conversational Agent
Conversation management using Foundry AI backend.

### 2. Foundry Task Agent
Structured task completion with Foundry models.

### 3. Hybrid Agent
Can switch between Foundry and other AI providers.

## Usage Example

```csharp
// Create Foundry agent with tenant configuration
var agent = new FoundryAgent(
    endpoint: tenantConfig.FoundryEndpoint,
    apiKey: tenantConfig.FoundryKey,
    modelName: "foundry-model-v1"
);

// Configure agent behavior
agent.SetSystemPrompt("You are an assistant for {tenant.Name}");

// Process request
var response = await agent.ProcessAsync(
    userMessage: "Analyze this data",
    context: tenantContext
);
```

## Foundry vs Azure OpenAI

### When to Use Foundry
- Specific Foundry model requirements
- Cost optimization strategies
- Geographic availability
- Vendor diversification
- Foundry-specific features

### When to Use Azure OpenAI
- Azure ecosystem integration
- GPT-4/3.5 specific capabilities
- Azure security requirements
- Managed identity support

## Configuration

### Foundry Configuration
```json
{
  "FoundryOptions": {
    "Endpoint": "https://foundry.example.com",
    "ApiKey": "your-foundry-key",
    "ModelName": "foundry-model",
    "MaxTokens": 2000,
    "Temperature": 0.7
  }
}
```

## Related Documentation
- [Agents Helpers](../MTOA.Agents.Helpers/README.md)
- [Agents Patterns AzureOpenAI](../MTOA.Agents.Patterns.Shared.AzureOpenAI/README.md)
- [Agents Patterns MultiAgent](../MTOA.Agents.Patterns.Shared.MultiAgent/README.md)

## Microsoft Documentation Resources

### Multi-Backend AI Strategies
- [AI architecture design patterns](https://learn.microsoft.com/azure/architecture/ai-ml/)
- [Choose an AI services technology](https://learn.microsoft.com/azure/architecture/data-guide/technology-choices/cognitive-services)

### Multi-Tenancy
- [Multi-tenant applications in Azure](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)
- [Tenant isolation approaches](https://learn.microsoft.com/azure/architecture/guide/multitenant/approaches/tenant-isolation-overview)

### AI Agent Design
- [Agent-based architecture](https://learn.microsoft.com/azure/architecture/guide/ai/agent-based-architecture)
- [Design intelligent applications](https://learn.microsoft.com/azure/architecture/ai-ml/guide/)

### Configuration Management
- [Configuration in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)
