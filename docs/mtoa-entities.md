# MTOA Entity Reference

Comprehensive documentation of all entities in the MTOA application, including their properties, relationships, and usage patterns.

## Table of Contents

- [Domain Entities](#domain-entities)
- [Operation Models](#operation-models)
- [Entity Relationships](#entity-relationships)
- [Property Reference](#property-reference)

## Domain Entities

### User

**Namespace:** `MTOA.Entities`  
**Purpose:** Base user entity representing system users

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `UserId` | string | Yes | Primary key, unique user identifier |
| `FullName` | string | No | User's full display name (default: empty string) |
| `Email` | string | Yes | User's email address |
| `DateCreated` | DateTime | No | Account creation timestamp |

#### Relationships
- **1:many** → `Group` (User creates multiple groups)
- **1:1** → `AppSettings` (User has one settings record)
- **Is-A** → `PhraseUser` (Inheritance relationship)

#### Database Table
`Users`

#### Usage
- Base class for authentication
- Referenced by Groups, AppSettings
- Extended by PhraseUser for password authentication

---

### PhraseUser

**Namespace:** `MTOA.Entities`  
**Purpose:** User entity with password authentication  
**Extends:** `User`

#### Additional Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `Phrase` | string | Yes | Hashed password (never stored in plain text) |

#### Inherited Properties
All properties from `User` (UserId, FullName, Email, DateCreated)

#### Relationships
- **Inherits:** `User` (Is-A relationship)
- **Used by:** `PhraseUserService` for authentication

#### Database Table
`Users` (single table, same as User)

#### Security Notes
- Password is hashed using `PasswordHasher` utility
- Never returned to client (cleared in `PhraseUserService`)
- Hash verification done server-side only

---

### Group

**Namespace:** `MTOA.Entities`  
**Purpose:** Container for organizing related links

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `GroupId` | string | Yes | Primary key, unique group identifier |
| `Name` | string | Yes | Group display name |
| `Description` | string | No | Group description (default: empty string) |
| `IsPublic` | bool | No | Public visibility flag |
| `DateCreated` | DateTime | No | Group creation timestamp |
| `User` | User | Yes | Owner of the group (navigation property) |
| `LinkItems` | List&lt;LinkItem&gt; | No | Links within group (default: empty list) |

#### Relationships
- **many:1** → `User` (Group belongs to one user)
- **1:many** → `LinkItem` (Group contains multiple links)

#### Database Table
`Groups`

#### Foreign Keys
- `UserId` → `Users.UserId`

#### Usage
- Organizes LinkItems into logical collections
- Can be public or private
- Each group owned by single user

---

### LinkItem

**Namespace:** `MTOA.Entities`  
**Purpose:** Individual link/bookmark within a group

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `LinkItemId` | string | Yes | Primary key, unique link identifier |
| `Name` | string | Yes | Link display name/title |
| `SourceLink` | string | Yes | URL of the link |
| `Description` | string | No | Link description (default: empty string) |
| `DateCreated` | DateTime | No | Link creation timestamp |
| `LastUpdated` | DateTime | No | Last modification timestamp |
| `Group` | Group | Yes | Parent group (navigation property) |

#### Relationships
- **many:1** → `Group` (LinkItem belongs to one group)

#### Database Table
`LinkItems`

#### Foreign Keys
- `GroupId` → `Groups.GroupId`

#### Usage
- Stored within Groups
- Represents bookmarks or resource links
- Cascade delete when parent Group is deleted

---

### Category

**Namespace:** `MTOA.Entities`  
**Purpose:** Classification/taxonomy for content

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `CategoryId` | string | Yes | Primary key, unique category identifier |
| `Name` | string | Yes | Category name |

#### Relationships
- **None** (Reference data, no direct relationships)
- **Conceptual:** Used as input for `ILinkGenerationService`

#### Database Table
`Categories`

#### Usage
- Reference/lookup data
- Used for categorizing link generation requests
- Independent entity (no foreign keys)

---

### AppSettings

**Namespace:** `MTOA.Entities`  
**Purpose:** User-specific application settings

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `AppSettingsId` | string | Yes | Primary key, unique settings identifier |
| `FromEmail` | string | Yes | Default sender email for notifications |
| `User` | User | Yes | Settings owner (navigation property) |

#### Relationships
- **1:1** → `User` (One settings record per user)

#### Database Table
`Settings`

#### Foreign Keys
- `UserId` → `Users.UserId`

#### Usage
- User preferences and configuration
- One settings record per user
- Upsert pattern (create if not exists, update if exists)

---

### LinkGenerationModel

**Namespace:** `MTOA.Entities`  
**Purpose:** AI-generated link metadata from external sources

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `Title` | string | Yes | Link title |
| `Description` | string | No | Link description (default: empty string) |
| `Url` | string | Yes | URL of the resource |
| `LastUpdated` | DateTime | No | Publication or last update date |

#### Relationships
- **None** (DTO/Transfer object, not persisted)

#### Database Table
None (not persisted, generated on-demand)

#### Usage
- Returned by `ILinkGenerationService.GetLinksAsync()`
- Generated from Microsoft Learn MCP API
- Used to populate new LinkItems
- Transient data (not stored in database)

---

## Operation Models

### DataOperation&lt;T&gt;

**Type:** Abstract class  
**Namespace:** `MTOA.Entities`  
**Purpose:** Base class for operation result wrappers

#### Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `Data` | T? | Yes | The payload data (nullable) |
| `Message` | string | Yes | Success or error message |

#### Relationships
- **Base for:** `OperationStatus<T>`, `ReturnObject<T>`

---

### OperationStatus&lt;T&gt;

**Extends:** `DataOperation<T>`  
**Namespace:** `MTOA.Entities`  
**Purpose:** Wrapper for mutation operations (Add, Update, Delete)

#### Additional Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `IsSuccess` | bool | Yes | Indicates operation success or failure |

#### Static Factory Methods

```csharp
OperationStatus<T>.Succeeded(T data, string message = "")
OperationStatus<T>.Failed(T data, string message = "")
```

#### Usage Pattern
- Used by: `IDataRepository<T>` methods
- Add operations
- Update operations
- Delete operations
- Returns success/failure with optional message

#### Example
```csharp
// Success
return OperationStatus<Group>.Succeeded(group, "Group created successfully");

// Failure
return OperationStatus<Group>.Failed(null, "Database error occurred");
```

---

### ReturnObject&lt;T&gt;

**Extends:** `DataOperation<T>`  
**Namespace:** `MTOA.Entities`  
**Purpose:** Wrapper for read operations (Get, Search)

#### Additional Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `HasBeenFound` | bool | Yes | Indicates if entity/entities were found |

#### Static Factory Methods

```csharp
ReturnObject<T>.Found(T data, string message = "")
ReturnObject<T>.NotFound(string message = "")
```

#### Usage Pattern
- Used by: `IReadRepository<T>` methods
- Get operations
- Search operations
- Returns found/not found with optional message

#### Example
```csharp
// Found
return ReturnObject<Group>.Found(group, "Group retrieved successfully");

// Not found
return ReturnObject<Group>.NotFound("Group does not exist");
```

---

## Entity Relationships

### Complete Relationship Diagram

```mermaid
erDiagram
    User ||--o{ Group : "creates (1:many)"
    User ||--|| AppSettings : "has (1:1)"
    User ||--o| PhraseUser : "extends (is-a)"
    Group ||--o{ LinkItem : "contains (1:many)"
    Group }o--|| User : "owned by (many:1)"
    LinkItem }o--|| Group : "belongs to (many:1)"
    
    User {
        string UserId PK
        string FullName
        string Email
        DateTime DateCreated
    }
    
    PhraseUser {
        string UserId PK
        string FullName
        string Email
        DateTime DateCreated
        string Phrase
    }
    
    Group {
        string GroupId PK
        string Name
        string Description
        bool IsPublic
        DateTime DateCreated
        string UserId FK
    }
    
    LinkItem {
        string LinkItemId PK
        string Name
        string SourceLink
        string Description
        DateTime DateCreated
        DateTime LastUpdated
        string GroupId FK
    }
    
    Category {
        string CategoryId PK
        string Name
    }
    
    AppSettings {
        string AppSettingsId PK
        string FromEmail
        string UserId FK
    }
    
    LinkGenerationModel {
        string Title
        string Description
        string Url
        DateTime LastUpdated
    }
```

### Relationship Summary

| Parent | Child | Type | Cardinality | Cascade Delete |
|--------|-------|------|-------------|----------------|
| User | Group | Composition | 1:many | Manual in code |
| User | AppSettings | Composition | 1:1 | Manual in code |
| User | PhraseUser | Inheritance | 1:1 | N/A |
| Group | LinkItem | Composition | 1:many | Manual in code |

---

## Property Reference

### Required vs Optional Properties

```mermaid
graph TD
    subgraph "User Entity"
        U1[UserId - Required]
        U2[Email - Required]
        U3[FullName - Optional]
        U4[DateCreated - Optional]
    end
    
    subgraph "Group Entity"
        G1[GroupId - Required]
        G2[Name - Required]
        G3[User - Required]
        G4[Description - Optional]
        G5[IsPublic - Optional]
        G6[LinkItems - Optional]
    end
    
    subgraph "LinkItem Entity"
        L1[LinkItemId - Required]
        L2[Name - Required]
        L3[SourceLink - Required]
        L4[Group - Required]
        L5[Description - Optional]
    end
    
    style U1 fill:#ffcccc
    style U2 fill:#ffcccc
    style G1 fill:#ffcccc
    style G2 fill:#ffcccc
    style G3 fill:#ffcccc
    style L1 fill:#ffcccc
    style L2 fill:#ffcccc
    style L3 fill:#ffcccc
    style L4 fill:#ffcccc
```

### Property Defaults

| Entity | Property | Default Value | Notes |
|--------|----------|---------------|-------|
| User | FullName | `string.Empty` | Empty if not provided |
| Group | Description | `string.Empty` | Empty if not provided |
| Group | LinkItems | `[]` | Empty list (C# 12 syntax) |
| LinkItem | Description | `string.Empty` | Empty if not provided |
| Category | - | - | No defaults |
| AppSettings | - | - | No defaults |
| LinkGenerationModel | Description | `string.Empty` | Empty if not provided |

### String Property Constraints

All string properties are standard .NET strings with no explicit length constraints at entity level (database may have constraints).

### DateTime Properties

| Entity | Property | Typically Set By | Notes |
|--------|----------|-----------------|-------|
| User | DateCreated | Application | Set on user registration |
| Group | DateCreated | Repository | Set to `DateTime.Now` on insert |
| LinkItem | DateCreated | Repository | Set to `DateTime.Now` on insert |
| LinkItem | LastUpdated | Application/AI | Updated by user or AI service |
| LinkGenerationModel | LastUpdated | AI Service | From external API |

## Usage Patterns

### Creating a New Group with Links

```csharp
var group = new Group
{
    GroupId = "", // Will be set by repository
    Name = "My Resources",
    Description = "Useful links",
    IsPublic = true,
    User = currentUser, // Required
    LinkItems = [
        new LinkItem {
            LinkItemId = "",
            Name = "Microsoft Learn",
            SourceLink = "https://learn.microsoft.com",
            Description = "Official documentation",
            Group = null // Will be set by repository
        }
    ]
};

var result = await groupRepository.AddAsync(group);
if (result.IsSuccess)
{
    // group.GroupId now populated
}
```

### User Authentication

```csharp
var result = await userService.LoginWithEmailAsync(email, password);
if (result.HasBeenFound)
{
    User user = result.Data; // PhraseUser with cleared password
}
```

## See Also

- [Architecture Overview](mtoa-architecture.md) - High-level architecture
- [Interface Reference](mtoa-interfaces.md) - Interface documentation
- [Implementation Reference](mtoa-implementations.md) - Implementation details
- [Database Schema](../infra/sql/diagram.md) - Database structure
