# MTOA.Agents.Patterns.Shared.AzureOpenAI

Shared patterns and implementations for Azure OpenAI-based AI agents in multi-tenant scenarios.

## Overview

This project provides reusable patterns and base implementations for creating AI agents using Azure OpenAI Service. It includes common patterns for agent orchestration, conversation management, and multi-tenant AI integration.

## Purpose

This library provides:
- Base classes for Azure OpenAI agents
- Common agent patterns and behaviors
- Conversation and context management
- Shared utilities for OpenAI integration
- Multi-tenant agent abstractions

## Architecture

```mermaid
graph TB
    subgraph "Application Layer"
        App[Multi-Tenant Application]
    end
    
    subgraph "Agent Helpers"
        Factory[AgentOpenAIFactory]
    end
    
    subgraph "MTOA.Agents.Patterns.Shared.AzureOpenAI"
        BaseAgent[Base Agent Classes]
        Patterns[Agent Patterns]
        Context[Context Management]
        Utils[Utilities]
    end
    
    subgraph "Azure Services"
        OpenAI[Azure OpenAI<br/>GPT-4/3.5]
    end
    
    App --> Factory
    Factory --> BaseAgent
    BaseAgent --> Patterns
    Patterns --> Context
    Patterns --> Utils
    Utils --> OpenAI
    
    style BaseAgent fill:#e1ffe1
    style Patterns fill:#ffe1e1
    style Context fill:#f5e1ff
    style OpenAI fill:#fff5e1
```

## Common Agent Patterns

### 1. Conversational Agent
Maintains conversation history and context across multiple turns.

### 2. Task-Oriented Agent
Focused on completing specific tasks with structured outputs.

### 3. RAG (Retrieval-Augmented Generation) Agent
Combines retrieval with generation for enhanced responses.

### 4. Multi-Step Agent
Breaks down complex tasks into multiple steps.

## Features

- **Context Management**: Track conversation history and user context
- **Prompt Templates**: Reusable prompt structures
- **Response Parsing**: Structured output handling
- **Error Handling**: Robust error recovery
- **Rate Limiting**: Manage API call limits
- **Tenant Isolation**: Separate contexts per tenant

## Usage Example

```csharp
// Create agent with tenant-specific configuration
var agent = new AzureOpenAIAgent(
    endpoint: tenantConfig.OpenAIEndpoint,
    apiKey: tenantConfig.OpenAIKey,
    deploymentName: "gpt-4"
);

// Set system prompt
agent.SetSystemPrompt("You are a helpful assistant for {tenant.Name}");

// Process user request
var response = await agent.ProcessAsync(
    userMessage: "Generate a summary report",
    context: tenantContext
);
```

## Related Documentation
- [Agents Helpers](../MTOA.Agents.Helpers/README.md)
- [Agents Patterns Foundry](../MTOA.Agents.Patterns.Shared.Foundry/README.md)
- [Agents Patterns MultiAgent](../MTOA.Agents.Patterns.Shared.MultiAgent/README.md)
- [Data.AI Project](../MTOA.Data.AI/README.md)

## Microsoft Documentation Resources

### Azure OpenAI Service
- [Azure OpenAI Service overview](https://learn.microsoft.com/azure/ai-services/openai/overview)
- [Azure OpenAI Service models](https://learn.microsoft.com/azure/ai-services/openai/concepts/models)
- [How to work with the ChatGPT and GPT-4 models](https://learn.microsoft.com/azure/ai-services/openai/how-to/chatgpt)

### AI Agent Patterns
- [Agent-based patterns](https://learn.microsoft.com/azure/architecture/guide/ai/agent-based-architecture)
- [Conversation AI design patterns](https://learn.microsoft.com/azure/architecture/ai-ml/guide/conversation-ai-design-patterns)

### Prompt Engineering
- [Introduction to prompt engineering](https://learn.microsoft.com/azure/ai-services/openai/concepts/prompt-engineering)
- [System message framework](https://learn.microsoft.com/azure/ai-services/openai/concepts/system-message)
- [Advanced prompt engineering](https://learn.microsoft.com/azure/ai-services/openai/concepts/advanced-prompt-engineering)

### Multi-Tenancy with AI
- [Multi-tenant applications in Azure](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)
- [Considerations for AI workloads in multitenant solutions](https://learn.microsoft.com/azure/architecture/guide/multitenant/service/openai)

### GitHub Resources
- [Azure OpenAI samples](https://github.com/Azure-Samples/openai)
- [Semantic Kernel](https://github.com/microsoft/semantic-kernel)
