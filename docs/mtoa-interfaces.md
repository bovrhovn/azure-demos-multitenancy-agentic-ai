# MTOA Interface Reference

Comprehensive documentation of all interfaces in the MTOA application, organized by namespace and purpose.

## Table of Contents

- [General Interfaces](#general-interfaces)
- [Read-Only Interfaces](#read-only-interfaces)
- [Generation Interfaces](#generation-interfaces)
- [Interface Hierarchy](#interface-hierarchy)

## General Interfaces

### IReadRepository&lt;T&gt;

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** Base interface for read-only data access operations  
**Type Constraint:** `where T : class`

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `GetAsync` | `id: string` | `Task<ReturnObject<T>>` | Retrieve a single entity by ID |
| `GetAsync` | None | `Task<List<T>>` | Retrieve all entities |
| `SearchAsync` | `searchTerm: string` | `Task<List<T>>` | Search entities by search term |

#### Relationship
- **1:many** - One interface, multiple implementations
- **Base for:** `IDataRepository<T>`, `IGroupReadRepository`, `ICategoryReadRepository`

---

### IDataRepository&lt;T&gt;

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** Full CRUD operations interface  
**Type Constraint:** `where T : class`  
**Extends:** `IReadRepository<T>`

#### Additional Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `AddAsync` | `entity: T` (required) | `Task<OperationStatus<T>>` | Create a new entity |
| `UpdateAsync` | `entity: T` (required) | `Task<OperationStatus<T>>` | Update an existing entity |
| `DeleteAsync` | `id: string` (required) | `Task<OperationStatus<T>>` | Delete an entity by ID |

#### Relationship
- **Extends:** `IReadRepository<T>` (1:1 inheritance)
- **Base for:** `IGroupRepository`
- **Implemented by:** `BaseRepository<T>` (abstract)

---

### IGroupRepository

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** Specialized repository for Group entity with additional link management  
**Extends:** `IDataRepository<Group>`

#### Additional Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `AddLinkToGroupAsync` | `linkItem: LinkItem` (required) | `Task<OperationStatus<LinkItem>>` | Add a single link to an existing group |

#### Required Arguments
- **linkItem.Name** (string, required)
- **linkItem.SourceLink** (string, required)
- **linkItem.Group.GroupId** (string, required)

#### Relationship
- **Extends:** `IDataRepository<Group>` (1:1 inheritance)
- **Implemented by:** `GroupRepository` (1:1)
- **Dependencies:** `Group`, `LinkItem` entities

---

### IUserService

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** User authentication operations

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `LoginWithEmailAsync` | `email: string` (required)<br/>`password: string` (required) | `Task<ReturnObject<User>>` | Authenticate user with email and password |

#### Relationship
- **Implemented by:** `PhraseUserService` (1:1)
- **Dependencies:** `User`, `PhraseUser` entities

---

### ISettingsService

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** User application settings management

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `UpdateAsync` | `settings: AppSettings` (required) | `Task<OperationStatus<AppSettings>>` | Create or update user settings |
| `GetAsync` | `userId: string` (required) | `Task<ReturnObject<AppSettings>>` | Retrieve user settings by user ID |

#### Required Arguments for UpdateAsync
- **settings.FromEmail** (string, required)
- **settings.User.UserId** (string, required)

#### Relationship
- **Implemented by:** `SettingsService` (1:1)
- **Dependencies:** `AppSettings`, `User` entities

---

### IEmailService

**Namespace:** `MTOA.Interfaces.General`  
**Purpose:** Email sending operations

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `SendEmailAsync` | `from: string` (required)<br/>`to: string` (required)<br/>`subject: string` (required)<br/>`body: string` (required) | `Task<bool>` | Send email via Azure Communication Services |

#### Relationship
- **Implemented by:** `AcsEmailService` (1:1)
- **External Dependency:** Azure Communication Services

---

## Read-Only Interfaces

### IGroupReadRepository

**Namespace:** `MTOA.Interfaces.Read`  
**Purpose:** Read-only operations for Group entity with user filtering  
**Extends:** `IReadRepository<Group>`

#### Additional Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `GetForUserAsync` | `userId: string` (required) | `Task<ReturnObject<List<Group>>>` | Retrieve all groups belonging to a specific user |

#### Relationship
- **Extends:** `IReadRepository<Group>` (1:1 inheritance)
- **Implemented by:** `GroupReadRepository` (1:1)
- **Extended by:** `IGroupRepository` (indirectly through `GroupRepository`)

---

### ICategoryReadRepository

**Namespace:** `MTOA.Interfaces.Read`  
**Purpose:** Read-only operations for Category entity  
**Extends:** `IReadRepository<Category>`

#### Additional Methods
None (uses only base interface methods)

#### Relationship
- **Extends:** `IReadRepository<Category>` (1:1 inheritance)
- **Implemented by:** `CategoryReadRepository` (1:1)

---

## Generation Interfaces

### ILinkGenerationService

**Namespace:** `MTOA.Interfaces.Generation`  
**Purpose:** AI-powered link generation and summarization

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `GetLinksAsync` | `category: string` (required)<br/>`topics: List<string>` (required) | `Task<List<LinkGenerationModel>>` | Generate relevant links using Azure OpenAI and Microsoft Learn MCP |
| `GenerateSummaryAsync` | `links: IEnumerable<string>` (params, required) | `Task<string>` | Generate a short summary for provided links |

#### Required Arguments for GetLinksAsync
- **category** (string, required) - The main category for link generation
- **topics** (List<string>, required) - Keywords to base search on

#### Relationship
- **Implemented by:** `LinkGenerationService` (1:1)
- **External Dependencies:** 
  - Azure OpenAI
  - Microsoft Learn MCP API
- **Returns:** `LinkGenerationModel` entities

---

### IRecommendationService

**Namespace:** `MTOA.Interfaces.Generation`  
**Purpose:** AI-powered recommendations for categories and topics

#### Methods

| Method | Parameters | Return Type | Description |
|--------|-----------|-------------|-------------|
| `GetRecommendationsAsync` | `input: string` (required)<br/>`maxResults: int` (optional, default: 5) | `Task<IReadOnlyList<string>>` | Get AI-powered recommendations based on input prompt |

#### Required Arguments
- **input** (string, required) - The prompt for generating recommendations

#### Relationship
- **Implemented by:** `DataRecommendationService` (1:1)
- **External Dependency:** Azure OpenAI

---

## Interface Hierarchy Diagram

```mermaid
graph TD
    IReadRepo["IReadRepository&lt;T&gt;<br/>---<br/>+GetAsync(id)<br/>+GetAsync()<br/>+SearchAsync(term)"]
    
    IDataRepo["IDataRepository&lt;T&gt;<br/>---<br/>+AddAsync(entity)<br/>+UpdateAsync(entity)<br/>+DeleteAsync(id)"]
    
    IGroupReadRepo["IGroupReadRepository<br/>---<br/>+GetForUserAsync(userId)"]
    
    ICategoryReadRepo["ICategoryReadRepository<br/>---<br/>(no additional methods)"]
    
    IGroupRepo["IGroupRepository<br/>---<br/>+AddLinkToGroupAsync(linkItem)"]
    
    IUserService["IUserService<br/>---<br/>+LoginWithEmailAsync(email, pwd)"]
    
    ISettingsService["ISettingsService<br/>---<br/>+UpdateAsync(settings)<br/>+GetAsync(userId)"]
    
    IEmailService["IEmailService<br/>---<br/>+SendEmailAsync(from, to, subj, body)"]
    
    ILinkGenService["ILinkGenerationService<br/>---<br/>+GetLinksAsync(category, topics)<br/>+GenerateSummaryAsync(links)"]
    
    IRecommendService["IRecommendationService<br/>---<br/>+GetRecommendationsAsync(input, max)"]
    
    IReadRepo --> IDataRepo
    IReadRepo --> IGroupReadRepo
    IReadRepo --> ICategoryReadRepo
    IDataRepo --> IGroupRepo
    
    style IReadRepo fill:#e1f5ff,stroke:#333,stroke-width:2px
    style IDataRepo fill:#ffe1f5,stroke:#333,stroke-width:2px
    style IGroupRepo fill:#f5ffe1,stroke:#333,stroke-width:2px
    style IGroupReadRepo fill:#f5ffe1,stroke:#333,stroke-width:2px
```

## Implementation Summary

| Interface | Implementation(s) | Layer | Ratio |
|-----------|------------------|-------|-------|
| `IReadRepository<T>` | `BaseRepository<T>` (abstract) | Data.SQL | 1:1 |
| `IDataRepository<T>` | `BaseRepository<T>` (abstract) | Data.SQL | 1:1 |
| `IGroupReadRepository` | `GroupReadRepository` | Data.SQL | 1:1 |
| `ICategoryReadRepository` | `CategoryReadRepository` | Data.SQL | 1:1 |
| `IGroupRepository` | `GroupRepository` | Data.SQL | 1:1 |
| `IUserService` | `PhraseUserService` | Data.SQL | 1:1 |
| `ISettingsService` | `SettingsService` | Data.SQL | 1:1 |
| `IEmailService` | `AcsEmailService` | GeneralServices | 1:1 |
| `ILinkGenerationService` | `LinkGenerationService` | Data.AI | 1:1 |
| `IRecommendationService` | `DataRecommendationService` | Data.AI | 1:1 |

**Note:** All interfaces have a 1:1 implementation ratio in the current architecture.

## See Also

- [Architecture Overview](mtoa-architecture.md) - High-level architecture diagrams
- [Implementation Reference](mtoa-implementations.md) - Detailed implementation documentation
- [Entity Reference](mtoa-entities.md) - Entity documentation
