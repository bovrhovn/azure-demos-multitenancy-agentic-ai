# MTOA.Agents.Patterns.Shared.MultiAgent

Multi-agent orchestration patterns for coordinating multiple AI agents in complex scenarios.

## Overview

This project provides patterns and implementations for orchestrating multiple AI agents working together. It supports agent collaboration, task delegation, and complex workflows involving multiple specialized agents.

## Purpose

This library provides:
- Multi-agent coordination patterns
- Agent orchestration and workflow management
- Inter-agent communication protocols
- Specialized agent roles and responsibilities
- Task decomposition and delegation
- Agent collaboration strategies

## Architecture

```mermaid
graph TB
    subgraph "Application Layer"
        App[Multi-Tenant Application]
    end
    
    subgraph "Multi-Agent Orchestration"
        Orchestrator[Agent Orchestrator]
        Coordinator[Agent Coordinator]
        Router[Agent Router]
    end
    
    subgraph "Specialized Agents"
        ResearchAgent[Research Agent<br/>Information Gathering]
        AnalysisAgent[Analysis Agent<br/>Data Processing]
        GenerationAgent[Generation Agent<br/>Content Creation]
        ReviewAgent[Review Agent<br/>Quality Check]
    end
    
    subgraph "AI Backends"
        AzureOpenAI[Azure OpenAI]
        FoundryAI[Foundry AI]
    end
    
    App --> Orchestrator
    Orchestrator --> Coordinator
    Coordinator --> Router
    
    Router --> ResearchAgent
    Router --> AnalysisAgent
    Router --> GenerationAgent
    Router --> ReviewAgent
    
    ResearchAgent --> AzureOpenAI
    AnalysisAgent --> AzureOpenAI
    GenerationAgent --> FoundryAI
    ReviewAgent --> AzureOpenAI
    
    ResearchAgent -.shares data.-> AnalysisAgent
    AnalysisAgent -.provides insights.-> GenerationAgent
    GenerationAgent -.submits output.-> ReviewAgent
    
    style Orchestrator fill:#e1ffe1
    style Coordinator fill:#ffe1e1
    style Router fill:#f5e1ff
    style ResearchAgent fill:#e1f5ff
    style AnalysisAgent fill:#ffe1ff
    style GenerationAgent fill:#fff5e1
    style ReviewAgent fill:#f5e1ff
```

## Multi-Agent Patterns

### 1. Sequential Pipeline
Agents process tasks in a defined sequence:
```
Input → Agent1 → Agent2 → Agent3 → Output
```

### 2. Parallel Processing
Multiple agents work on different aspects simultaneously:
```
        ┌─ Agent1 ─┐
Input ──┼─ Agent2 ─┼── Merge → Output
        └─ Agent3 ─┘
```

### 3. Hierarchical Orchestration
Master agent delegates to specialized sub-agents:
```
Master Agent
├─ Specialist A
├─ Specialist B
└─ Specialist C
```

### 4. Collaborative Team
Agents collaborate with shared context:
```
Agent1 ⟷ Shared Context ⟷ Agent2
          ⇅
        Agent3
```

## Agent Roles

### Research Agent
- Information gathering
- Web search and data collection
- Context building

### Analysis Agent
- Data processing and analysis
- Pattern recognition
- Insights generation

### Generation Agent
- Content creation
- Report writing
- Code generation

### Review Agent
- Quality assurance
- Fact checking
- Output validation

### Coordinator Agent
- Task delegation
- Agent selection
- Result aggregation

## Workflow Example

```mermaid
sequenceDiagram
    participant User
    participant Orchestrator
    participant Research as Research Agent
    participant Analysis as Analysis Agent
    participant Generation as Generation Agent
    participant Review as Review Agent
    
    User->>Orchestrator: Complex Task Request
    Orchestrator->>Research: Gather Information
    Research-->>Orchestrator: Research Results
    
    Orchestrator->>Analysis: Analyze Data
    Analysis-->>Orchestrator: Analysis Results
    
    Orchestrator->>Generation: Create Content
    Generation-->>Orchestrator: Generated Content
    
    Orchestrator->>Review: Review Output
    Review-->>Orchestrator: Approved/Revised
    
    Orchestrator-->>User: Final Result
```

## Usage Example

```csharp
// Create multi-agent orchestrator
var orchestrator = new MultiAgentOrchestrator();

// Register specialized agents
orchestrator.RegisterAgent("research", new ResearchAgent(azureOpenAI));
orchestrator.RegisterAgent("analysis", new AnalysisAgent(azureOpenAI));
orchestrator.RegisterAgent("generation", new GenerationAgent(foundryAI));
orchestrator.RegisterAgent("review", new ReviewAgent(azureOpenAI));

// Define workflow
var workflow = new AgentWorkflow()
    .AddStep("research", "Gather information about topic")
    .AddStep("analysis", "Analyze gathered data")
    .AddStep("generation", "Create comprehensive report")
    .AddStep("review", "Review and validate report");

// Execute workflow
var result = await orchestrator.ExecuteWorkflowAsync(
    workflow,
    userRequest: "Create market analysis report",
    tenantContext: tenant
);
```

## Features

### Task Decomposition
Break complex tasks into manageable sub-tasks for different agents.

### Agent Selection
Dynamically select appropriate agents based on task requirements.

### Context Sharing
Share information between agents during workflow execution.

### Error Recovery
Handle agent failures and retry strategies.

### Result Aggregation
Combine outputs from multiple agents into coherent results.

## Multi-Tenant Considerations

### Tenant Isolation
- Each tenant has isolated agent contexts
- Separate configurations per tenant
- Tenant-specific agent pools

### Resource Management
- Manage API quotas across agents
- Balance load between agents
- Optimize costs per tenant

### Security
- Validate agent communications
- Prevent cross-tenant data leakage
- Audit agent operations

## Related Documentation
- [Agents Helpers](../MTOA.Agents.Helpers/README.md)
- [Agents Patterns AzureOpenAI](../MTOA.Agents.Patterns.Shared.AzureOpenAI/README.md)
- [Agents Patterns Foundry](../MTOA.Agents.Patterns.Shared.Foundry/README.md)
- [Data.AI Project](../MTOA.Data.AI/README.md)

## Microsoft Documentation Resources

### Multi-Agent Systems
- [Agent-based architecture](https://learn.microsoft.com/azure/architecture/guide/ai/agent-based-architecture)
- [Orchestration patterns](https://learn.microsoft.com/azure/architecture/patterns/orchestrator)

### AI Design Patterns
- [AI architecture design patterns](https://learn.microsoft.com/azure/architecture/ai-ml/)
- [Conversation AI design patterns](https://learn.microsoft.com/azure/architecture/ai-ml/guide/conversation-ai-design-patterns)

### Azure OpenAI
- [Azure OpenAI Service overview](https://learn.microsoft.com/azure/ai-services/openai/overview)
- [Function calling with Azure OpenAI](https://learn.microsoft.com/azure/ai-services/openai/how-to/function-calling)

### Workflow Orchestration
- [Durable Functions overview](https://learn.microsoft.com/azure/azure-functions/durable/durable-functions-overview)
- [Logic Apps overview](https://learn.microsoft.com/azure/logic-apps/logic-apps-overview)

### Multi-Tenancy
- [Multi-tenant applications in Azure](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)

### GitHub Resources
- [Semantic Kernel](https://github.com/microsoft/semantic-kernel) - Multi-agent patterns
- [AutoGen](https://github.com/microsoft/autogen) - Multi-agent framework
- [Azure OpenAI samples](https://github.com/Azure-Samples/openai)
