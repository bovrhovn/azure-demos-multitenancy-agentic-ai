# MTOA Implementation Reference

Detailed documentation of all interface implementations in the MTOA application, including their dependencies, database operations, and usage patterns.

## Table of Contents

- [Data Access Layer (MTOA.Data.SQL)](#data-access-layer-mtoadatasql)
- [AI Services Layer (MTOA.Data.AI)](#ai-services-layer-mtoadataai)
- [General Services Layer (MTOA.GeneralServices)](#general-services-layer-mtoageneralservices)
- [Implementation Mapping Matrix](#implementation-mapping-matrix)

## Data Access Layer (MTOA.Data.SQL)

All implementations use **Dapper** as the ORM and depend on `IDbConnection` for database access.

### BaseRepository&lt;T&gt;

**Type:** Abstract class  
**Implements:** `IDataRepository<T>`  
**Namespace:** `MTOA.Data.SQL.General`

#### Constructor
```csharp
BaseRepository(IDbConnection connection)
```

#### Purpose
Provides a base implementation template for repositories with default placeholder implementations.

#### Dependencies
- `IDbConnection` (required) - Database connection

#### Implementation Notes
- All methods throw `NotImplementedException` by default
- Designed to be extended by concrete repository classes
- Provides `Connection` property for derived classes

#### Methods Implementation Status

| Method | Status | Default Behavior |
|--------|--------|-----------------|
| `GetAsync(string id)` | Placeholder | Returns `ReturnObject<T>.NotFound("Not implemented")` |
| `GetAsync()` | Placeholder | Returns empty list |
| `SearchAsync(string searchTerm)` | Placeholder | Returns empty list |
| `AddAsync(T entity)` | Not Implemented | Throws `NotImplementedException` |
| `UpdateAsync(T entity)` | Not Implemented | Throws `NotImplementedException` |
| `DeleteAsync(string id)` | Not Implemented | Throws `NotImplementedException` |

---

### GroupReadRepository

**Implements:** `IGroupReadRepository`  
**Namespace:** `MTOA.Data.SQL.Read`

#### Constructor
```csharp
GroupReadRepository(IDbConnection currentDbConnection, ILogger groupLogger)
```

#### Dependencies
- `IDbConnection` (required) - SQL Server connection
- `ILogger` (required) - Structured logging

#### Database Tables Used
- `Groups` - Main group data
- `Users` - User information
- `LinkItems` - Link items within groups

#### Methods

##### GetAsync(string id)
- **Returns:** `Task<ReturnObject<Group>>`
- **SQL Queries:** 3 queries (Groups, Users, LinkItems) using `QueryMultipleAsync`
- **Join Type:** JOIN between Groups and Users, LinkItems
- **Error Handling:** Returns `ReturnObject<Group>.NotFound()` on exception

##### GetAsync()
- **Returns:** `Task<List<Group>>`
- **SQL Strategy:** Single query with LEFT JOIN to handle groups without links
- **Mapping:** Multi-mapping with Dapper (Group, PhraseUser, LinkItem)
- **Split Points:** `UserId`, `LinkItemId`
- **Ordering:** `DateCreated DESC`, `Name ASC`

##### SearchAsync(string searchTerm)
- **Returns:** `Task<List<Group>>`
- **Search Fields:** Group.Name, Group.Description, LinkItem.Name, LinkItem.Description
- **Match Type:** LIKE with wildcard (`%{searchTerm}%`)
- **Empty Term Behavior:** Returns all groups ordered by date

##### GetForUserAsync(string userId)
- **Returns:** `Task<ReturnObject<List<Group>>>`
- **Filter:** WHERE `u.UserId = @userId`
- **Purpose:** Retrieve all groups belonging to specific user

#### Relationship
- **1:1** - Implements `IGroupReadRepository`
- **Extended by:** `GroupRepository`

---

### GroupRepository

**Implements:** `IGroupRepository`  
**Extends:** `GroupReadRepository`  
**Namespace:** `MTOA.Data.SQL.General`

#### Constructor
```csharp
GroupRepository(IDbConnection currentDbConnection, ILogger groupLogger)
```

#### Dependencies
- `IDbConnection` (required)
- `ILogger` (required)

#### Methods

##### AddAsync(Group groupOfLinks)
- **Returns:** `Task<OperationStatus<Group>>`
- **Operations:**
  1. Insert Group record → Get SCOPE_IDENTITY
  2. For each LinkItem: Insert LinkItem → Get SCOPE_IDENTITY
- **Transaction:** Manual (sequential inserts)
- **Sets:** `GroupId`, `LinkItemId` on success

##### UpdateAsync(Group linkGroup)
- **Returns:** `Task<OperationStatus<Group>>`
- **Operations:**
  1. UPDATE Groups SET Name, Description, IsPublic
  2. DELETE all existing LinkItems for group
  3. INSERT new LinkItems
  4. GET updated Group via `GetAsync()`
- **Strategy:** Replace all links (delete + insert)

##### DeleteAsync(string id)
- **Returns:** `Task<OperationStatus<Group>>`
- **Operations:**
  1. DELETE FROM LinkItems WHERE GroupId = @groupId
  2. DELETE FROM Groups WHERE GroupId = @groupId
- **Cascade:** Manual cascade delete (LinkItems first)
- **Validation:** Checks `rowsAffected` to verify group existed

##### AddLinkToGroupAsync(LinkItem linkItem)
- **Returns:** `Task<OperationStatus<LinkItem>>`
- **Operation:** INSERT single LinkItem to existing group
- **Sets:** `LinkItemId` on success

#### Relationship
- **1:1** - Implements `IGroupRepository`
- **Inherits:** `GroupReadRepository` (all read methods)

---

### CategoryReadRepository

**Implements:** `ICategoryReadRepository`  
**Namespace:** `MTOA.Data.SQL.Read`

#### Constructor
```csharp
CategoryReadRepository(IDbConnection connection, ILogger logger)
```

#### Dependencies
- `IDbConnection` (required)
- `ILogger` (required)

#### Database Table Used
- `Categories` - Category master data

#### Methods

##### GetAsync(string id)
- **Returns:** `Task<ReturnObject<Category>>`
- **SQL:** `SELECT CategoryId, Name FROM Categories WHERE Id = @categoryId`
- **Note:** Simple single-row retrieval

##### GetAsync()
- **Returns:** `Task<List<Category>>`
- **SQL:** `SELECT CategoryId, Name FROM Categories`
- **Purpose:** Get all categories

##### SearchAsync(string searchTerm)
- **Returns:** `Task<List<Category>>`
- **Search Field:** Name
- **Match Type:** LIKE pattern
- **Empty Term:** Returns all categories via `GetAsync()`

#### Relationship
- **1:1** - Implements `ICategoryReadRepository`

---

### PhraseUserService

**Implements:** `IUserService`  
**Namespace:** `MTOA.Data.SQL.General`

#### Constructor
```csharp
PhraseUserService(IDbConnection connection, ILogger logger)
```

#### Dependencies
- `IDbConnection` (required)
- `ILogger` (required)
- `PasswordHasher` (static utility from MTOA.Shared)

#### Database Table Used
- `Users` - User authentication data

#### Methods

##### LoginWithEmailAsync(string email, string password)
- **Returns:** `Task<ReturnObject<User>>`
- **Steps:**
  1. Query user by email
  2. Verify password hash using `PasswordHasher.VerifyPassword()`
  3. Return user without password hash
- **Security:** Clears password hash before returning user
- **Error Handling:** Generic error message for security

#### Relationship
- **1:1** - Implements `IUserService`
- **Uses:** `PhraseUser` entity (password-based user)

---

### SettingsService

**Implements:** `ISettingsService`  
**Namespace:** `MTOA.Data.SQL.General`

#### Constructor
```csharp
SettingsService(IDbConnection connection, ILogger logger)
```

#### Dependencies
- `IDbConnection` (required)
- `ILogger` (required)

#### Database Table Used
- `Settings` - User application settings

#### Methods

##### UpdateAsync(AppSettings settings)
- **Returns:** `Task<OperationStatus<AppSettings>>`
- **Strategy:** Upsert pattern
  1. Check if settings exist for user
  2. If not exists: INSERT new settings
  3. If exists: UPDATE existing settings
- **Returns:** New or updated settings with SettingsId

##### GetAsync(string userId)
- **Returns:** `Task<ReturnObject<AppSettings>>`
- **SQL:** JOIN Settings with Users
- **Purpose:** Get user settings with user details

#### Relationship
- **1:1** - Implements `ISettingsService`

---

## AI Services Layer (MTOA.Data.AI)

### LinkGenerationService

**Implements:** `ILinkGenerationService`  
**Namespace:** `MTOA.Data.AI`

#### Constructor
```csharp
LinkGenerationService(ILogger logger, string endpoint, string deployment, string apiKey = "")
```

#### Dependencies
- `ILogger` (required)
- `endpoint: string` (required) - Azure OpenAI endpoint
- `deployment: string` (required) - Model deployment name
- `apiKey: string` (optional) - Uses DefaultAzureCredential if empty

#### External Services
- **Azure OpenAI** - Chat completion and AI agents
- **Microsoft Learn MCP API** - `https://learn.microsoft.com/api/mcp`

#### Methods

##### GetLinksAsync(string category, List&lt;string&gt; topics)
- **Returns:** `Task<List<LinkGenerationModel>>`
- **Process:**
  1. Initialize MCP client to Microsoft Learn API
  2. List available MCP tools
  3. Create AI agent with system instructions
  4. Request structured JSON response
  5. Parse JSON to `List<LinkGenerationModel>`
- **AI Model:** Uses specified deployment
- **Output Format:** JSON array with title, description, link, published date
- **Error Handling:** Returns empty list on failure

##### GenerateSummaryAsync(params IEnumerable&lt;string&gt; links)
- **Returns:** `Task<string>`
- **Process:**
  1. Create chat completion request
  2. System message: Technical summary instructions
  3. Request plain text summary (max 400 chars, 4 sentences)
- **Parameters:**
  - Temperature: 1.0
  - TopP: 1.0
  - FrequencyPenalty: 0.0
  - PresencePenalty: 0.0
- **Error Handling:** Returns empty string on failure

#### Relationship
- **1:1** - Implements `ILinkGenerationService`
- **External:** 1:1 with Azure OpenAI, 1:1 with MS Learn MCP

---

### DataRecommendationService

**Implements:** `IRecommendationService`  
**Namespace:** `MTOA.Data.AI`

#### Constructor
```csharp
DataRecommendationService(ILogger logger, string endpoint, string deployment, string apiKey = "")
```

#### Dependencies
- `ILogger` (required)
- `endpoint: string` (required) - Azure OpenAI endpoint
- `deployment: string` (required) - Model deployment name
- `apiKey: string` (optional) - Uses DefaultAzureCredential if empty

#### External Services
- **Azure OpenAI** - Chat completion

#### Methods

##### GetRecommendationsAsync(string input, int maxResults = 5)
- **Returns:** `Task<IReadOnlyList<string>>`
- **Process:**
  1. Create chat completion request
  2. System message: "Recommendation engine for Microsoft products"
  3. Request semicolon-separated results
  4. Split and return as list
- **Parameters:**
  - Temperature: 1.0
  - TopP: 1.0
  - FrequencyPenalty: 0.0
  - PresencePenalty: 0.0
- **Default Max Results:** 5 (configurable)
- **Error Handling:** Returns empty list on failure

#### Relationship
- **1:1** - Implements `IRecommendationService`
- **External:** 1:1 with Azure OpenAI

---

## General Services Layer (MTOA.GeneralServices)

### AcsEmailService

**Implements:** `IEmailService`  
**Namespace:** `MTOA.GeneralServices`

#### Constructor
```csharp
AcsEmailService(string connectionString, ILogger logger)
```

#### Dependencies
- `connectionString: string` (required) - Azure Communication Services connection string
- `ILogger` (required)

#### External Services
- **Azure Communication Services** - Email delivery

#### Methods

##### SendEmailAsync(string from, string to, string subject, string body)
- **Returns:** `Task<bool>`
- **Process:**
  1. Create EmailClient with connection string
  2. Send email with WaitUntil.Completed
- **Wait Strategy:** Synchronous wait until sent
- **Return:** `true` on success, `false` on exception

#### Relationship
- **1:1** - Implements `IEmailService`
- **External:** 1:1 with Azure Communication Services

---

## Implementation Mapping Matrix

### Complete Interface to Implementation Mapping

```mermaid
graph LR
    subgraph "Interfaces"
        I1["IReadRepository&lt;T&gt;"]
        I2["IDataRepository&lt;T&gt;"]
        I3["IGroupReadRepository"]
        I4["ICategoryReadRepository"]
        I5["IGroupRepository"]
        I6["IUserService"]
        I7["ISettingsService"]
        I8["IEmailService"]
        I9["ILinkGenerationService"]
        I10["IRecommendationService"]
    end
    
    subgraph "Implementations"
        C1["BaseRepository&lt;T&gt;<br/>(Abstract)"]
        C2["GroupReadRepository"]
        C3["CategoryReadRepository"]
        C4["GroupRepository"]
        C5["PhraseUserService"]
        C6["SettingsService"]
        C7["AcsEmailService"]
        C8["LinkGenerationService"]
        C9["DataRecommendationService"]
    end
    
    I2 -->|"1:1"| C1
    I3 -->|"1:1"| C2
    I4 -->|"1:1"| C3
    I5 -->|"1:1"| C4
    I6 -->|"1:1"| C5
    I7 -->|"1:1"| C6
    I8 -->|"1:1"| C7
    I9 -->|"1:1"| C8
    I10 -->|"1:1"| C9
    
    C2 -.extends.-> C4
```

### Implementation Summary Table

| Interface | Implementation | Project | Dependencies | Relationship |
|-----------|----------------|---------|--------------|--------------|
| `IReadRepository<T>` | `BaseRepository<T>` | MTOA.Data.SQL | IDbConnection | 1:1 |
| `IDataRepository<T>` | `BaseRepository<T>` | MTOA.Data.SQL | IDbConnection | 1:1 |
| `IGroupReadRepository` | `GroupReadRepository` | MTOA.Data.SQL | IDbConnection, ILogger | 1:1 |
| `ICategoryReadRepository` | `CategoryReadRepository` | MTOA.Data.SQL | IDbConnection, ILogger | 1:1 |
| `IGroupRepository` | `GroupRepository` | MTOA.Data.SQL | IDbConnection, ILogger, GroupReadRepository | 1:1, extends GroupReadRepository |
| `IUserService` | `PhraseUserService` | MTOA.Data.SQL | IDbConnection, ILogger, PasswordHasher | 1:1 |
| `ISettingsService` | `SettingsService` | MTOA.Data.SQL | IDbConnection, ILogger | 1:1 |
| `IEmailService` | `AcsEmailService` | MTOA.GeneralServices | ACS Connection String, ILogger | 1:1 |
| `ILinkGenerationService` | `LinkGenerationService` | MTOA.Data.AI | Azure OpenAI, MCP Client, ILogger | 1:1 |
| `IRecommendationService` | `DataRecommendationService` | MTOA.Data.AI | Azure OpenAI, ILogger | 1:1 |

### Dependency Graph

```mermaid
graph TB
    subgraph "Infrastructure"
        DB[(SQL Server)]
        AOAI[Azure OpenAI]
        ACS[Azure Comm Services]
        MSMCP[MS Learn MCP]
    end
    
    subgraph "Data.SQL Implementations"
        GRP[GroupRepository]
        GRPR[GroupReadRepository]
        CATR[CategoryReadRepository]
        USRS[PhraseUserService]
        SETS[SettingsService]
    end
    
    subgraph "Data.AI Implementations"
        LINKS[LinkGenerationService]
        RECO[DataRecommendationService]
    end
    
    subgraph "GeneralServices Implementations"
        EMAIL[AcsEmailService]
    end
    
    GRP --> DB
    GRPR --> DB
    CATR --> DB
    USRS --> DB
    SETS --> DB
    
    LINKS --> AOAI
    LINKS --> MSMCP
    RECO --> AOAI
    
    EMAIL --> ACS
    
    GRP -.extends.-> GRPR
```

## See Also

- [Architecture Overview](mtoa-architecture.md) - High-level architecture
- [Interface Reference](mtoa-interfaces.md) - Interface documentation
- [Entity Reference](mtoa-entities.md) - Entity documentation
