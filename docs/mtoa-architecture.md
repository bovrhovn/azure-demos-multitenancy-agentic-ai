# MTOA Architecture Overview

This document provides a comprehensive overview of the Multi-Tenancy Orchestration Application (MTOA) architecture, including all interfaces, implementations, entities, and their relationships.

## Table of Contents

- [Interface Hierarchy](#interface-hierarchy)
- [Implementation Mapping](#implementation-mapping)
- [Entity Relationships](#entity-relationships)
- [Service Dependencies](#service-dependencies)
- [Detailed Component Documentation](#detailed-component-documentation)

## Interface Hierarchy

The MTOA application follows a layered interface design with generic base interfaces and specialized implementations.

```mermaid
classDiagram
    class IReadRepository~T~ {
        <<interface>>
        +GetAsync(id: string) Task~ReturnObject~T~~
        +GetAsync() Task~List~T~~
        +SearchAsync(searchTerm: string) Task~List~T~~
    }
    
    class IDataRepository~T~ {
        <<interface>>
        +AddAsync(entity: T) Task~OperationStatus~T~~
        +UpdateAsync(entity: T) Task~OperationStatus~T~~
        +DeleteAsync(id: string) Task~OperationStatus~T~~
    }
    
    class IGroupReadRepository {
        <<interface>>
        +GetForUserAsync(userId: string) Task~ReturnObject~List~Group~~~
    }
    
    class ICategoryReadRepository {
        <<interface>>
    }
    
    class IGroupRepository {
        <<interface>>
        +AddLinkToGroupAsync(linkItem: LinkItem) Task~OperationStatus~LinkItem~~
    }
    
    IReadRepository~T~ <|-- IDataRepository~T~ : extends
    IReadRepository~Group~ <|-- IGroupReadRepository : extends
    IReadRepository~Category~ <|-- ICategoryReadRepository : extends
    IDataRepository~Group~ <|-- IGroupRepository : extends
```

## Implementation Mapping

This diagram shows how interfaces are implemented by concrete classes across different layers.

```mermaid
graph TB
    subgraph "Interfaces Layer"
        IReadRepo["IReadRepository&lt;T&gt;"]
        IDataRepo["IDataRepository&lt;T&gt;"]
        IGroupReadRepo["IGroupReadRepository"]
        ICategoryReadRepo["ICategoryReadRepository"]
        IGroupRepo["IGroupRepository"]
        IUserService["IUserService"]
        ISettingsService["ISettingsService"]
        IEmailService["IEmailService"]
        ILinkGenService["ILinkGenerationService"]
        IRecommendService["IRecommendationService"]
    end
    
    subgraph "Data Access Layer"
        BaseRepo["BaseRepository&lt;T&gt;<br/>(Abstract)"]
        GroupReadRepo["GroupReadRepository"]
        CategoryReadRepo["CategoryReadRepository"]
        GroupRepo["GroupRepository"]
        PhraseUserService["PhraseUserService"]
        SettingsService["SettingsService"]
    end
    
    subgraph "AI Services"
        LinkGenService["LinkGenerationService"]
        DataRecommendService["DataRecommendationService"]
    end
    
    subgraph "General Services"
        AcsEmailService["AcsEmailService"]
    end
    
    IDataRepo -.implements.-> BaseRepo
    IGroupReadRepo -.implements.-> GroupReadRepo
    ICategoryReadRepo -.implements.-> CategoryReadRepo
    IGroupRepo -.implements.-> GroupRepo
    IUserService -.implements.-> PhraseUserService
    ISettingsService -.implements.-> SettingsService
    IEmailService -.implements.-> AcsEmailService
    ILinkGenService -.implements.-> LinkGenService
    IRecommendService -.implements.-> DataRecommendService
    
    GroupReadRepo -.extends.-> GroupRepo
    
    style BaseRepo fill:#f9f,stroke:#333
    style GroupReadRepo fill:#bbf,stroke:#333
    style CategoryReadRepo fill:#bbf,stroke:#333
    style GroupRepo fill:#bbf,stroke:#333
    style PhraseUserService fill:#bbf,stroke:#333
    style SettingsService fill:#bbf,stroke:#333
    style LinkGenService fill:#bfb,stroke:#333
    style DataRecommendService fill:#bfb,stroke:#333
    style AcsEmailService fill:#fbb,stroke:#333
```

## Entity Relationships

Entity relationship diagram showing the domain model and how entities relate to each other.

```mermaid
erDiagram
    User ||--o{ Group : creates
    User ||--o| PhraseUser : "is-a"
    User ||--|| AppSettings : has
    Group ||--o{ LinkItem : contains
    Group }o--|| User : "belongs to"
    LinkItem }o--|| Group : "belongs to"
    
    User {
        string UserId PK "required"
        string FullName
        string Email "required"
        DateTime DateCreated
    }
    
    PhraseUser {
        string UserId PK "inherited"
        string FullName "inherited"
        string Email "inherited"
        DateTime DateCreated "inherited"
        string Phrase "required, password hash"
    }
    
    Group {
        string GroupId PK "required"
        string Name "required"
        string Description
        bool IsPublic
        DateTime DateCreated
        User User "required, 1:many"
        List~LinkItem~ LinkItems "0:many"
    }
    
    LinkItem {
        string LinkItemId PK "required"
        string Name "required"
        string SourceLink "required"
        string Description
        DateTime DateCreated
        DateTime LastUpdated
        Group Group "required, many:1"
    }
    
    Category {
        string CategoryId PK "required"
        string Name "required"
    }
    
    AppSettings {
        string AppSettingsId PK "required"
        string FromEmail "required"
        User User "required, 1:1"
    }
    
    LinkGenerationModel {
        string Title "required"
        string Description
        string Url "required"
        DateTime LastUpdated
    }
```

## Service Dependencies

This diagram illustrates the dependencies between services and the layers they operate in.

```mermaid
graph TB
    subgraph "Web Layer"
        LinkGeneratorWeb["MTOA.LinkGenerator<br/>(Razor Pages)"]
        LinkGeneratorApi["MTOA.LinkGenerator.Api<br/>(REST API)"]
    end
    
    subgraph "Service Layer Dependencies"
        IGroupRepo2["IGroupRepository"]
        IGroupReadRepo2["IGroupReadRepository"]
        ICategoryReadRepo2["ICategoryReadRepository"]
        IUserService2["IUserService"]
        ISettingsService2["ISettingsService"]
        IEmailService2["IEmailService"]
        ILinkGenService2["ILinkGenerationService"]
        IRecommendService2["IRecommendationService"]
    end
    
    subgraph "Data Layer"
        MTOASQL["MTOA.Data.SQL<br/>(Dapper + SQL Server)"]
        MTOAAI["MTOA.Data.AI<br/>(Azure OpenAI)"]
        GeneralServices["MTOA.GeneralServices<br/>(Azure Comm Services)"]
    end
    
    subgraph "External Dependencies"
        SQLServer["SQL Server Database"]
        AzureOpenAI["Azure OpenAI"]
        AzureComm["Azure Communication<br/>Services"]
        MSLearnMCP["Microsoft Learn<br/>MCP API"]
    end
    
    LinkGeneratorWeb --> IGroupRepo2
    LinkGeneratorWeb --> IGroupReadRepo2
    LinkGeneratorWeb --> ICategoryReadRepo2
    LinkGeneratorWeb --> IUserService2
    LinkGeneratorWeb --> ISettingsService2
    LinkGeneratorWeb --> ILinkGenService2
    LinkGeneratorWeb --> IRecommendService2
    
    LinkGeneratorApi --> IGroupRepo2
    LinkGeneratorApi --> IEmailService2
    LinkGeneratorApi --> ILinkGenService2
    
    IGroupRepo2 --> MTOASQL
    IGroupReadRepo2 --> MTOASQL
    ICategoryReadRepo2 --> MTOASQL
    IUserService2 --> MTOASQL
    ISettingsService2 --> MTOASQL
    
    ILinkGenService2 --> MTOAAI
    IRecommendService2 --> MTOAAI
    IEmailService2 --> GeneralServices
    
    MTOASQL --> SQLServer
    MTOAAI --> AzureOpenAI
    MTOAAI --> MSLearnMCP
    GeneralServices --> AzureComm
    
    style LinkGeneratorWeb fill:#e1f5ff,stroke:#333
    style LinkGeneratorApi fill:#e1f5ff,stroke:#333
    style MTOASQL fill:#bbf,stroke:#333
    style MTOAAI fill:#bfb,stroke:#333
    style GeneralServices fill:#fbb,stroke:#333
```

## Detailed Component Documentation

### Core Components

| Component | Description | Dependencies |
|-----------|-------------|--------------|
| **MTOA.Interfaces** | Contains all interface definitions | MTOA.Entities |
| **MTOA.Entities** | Domain models and data transfer objects | None |
| **MTOA.Data.SQL** | SQL Server data access using Dapper | MTOA.Interfaces, MTOA.Entities, Dapper, IDbConnection |
| **MTOA.Data.AI** | Azure OpenAI integration services | MTOA.Interfaces, MTOA.Entities, Azure.AI.OpenAI |
| **MTOA.GeneralServices** | External service integrations | MTOA.Interfaces, Azure Communication Services |
| **MTOA.LinkGenerator** | Web UI (Razor Pages) | All service interfaces |
| **MTOA.LinkGenerator.Api** | REST API | Selected service interfaces |

### Operation Models

The application uses two specialized wrapper types for handling operation results:

#### OperationStatus&lt;T&gt;
Used for **mutation operations** (Add, Update, Delete):
- `IsSuccess: bool` - Indicates if operation succeeded
- `Data: T` - The entity affected
- `Message: string` - Success or error message

#### ReturnObject&lt;T&gt;
Used for **read operations** (Get, Search):
- `HasBeenFound: bool` - Indicates if entity was found
- `Data: T` - The entity retrieved
- `Message: string` - Additional information

## See Also

- [Interface Reference](mtoa-interfaces.md) - Detailed interface documentation
- [Implementation Reference](mtoa-implementations.md) - Implementation details and mappings
- [Entity Reference](mtoa-entities.md) - Entity properties and relationships
