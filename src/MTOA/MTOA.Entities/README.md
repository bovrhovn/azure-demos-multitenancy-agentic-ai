# MTOA.Entities

Domain entities and data models for the Multi-Tenancy Orchestration Application.

## Overview

MTOA.Entities contains all the domain models, data transfer objects (DTOs), and entity classes used throughout the MTOA application. These classes represent the core business objects and database entities.

## Purpose

This project provides:
- Domain entity definitions
- Data models for database tables
- DTOs for data transfer between layers
- Operation result models
- Shared data structures

## Entity Classes

### Entity Relationship Diagram

```mermaid
erDiagram
    User ||--o{ Group : "creates"
    User ||--o| PhraseUser : "is-a"
    User ||--|| AppSettings : "has"
    Group ||--o{ LinkItem : "contains"
    Group }o--|| User : "belongs to"
    LinkItem }o--|| Group : "belongs to"
    Group }o--o{ Category : "categorized by"
    
    User {
        int UserId PK
        string FullName
        string Email
        DateTime DateCreated
    }
    
    PhraseUser {
        int UserId PK "inherited"
        string FullName "inherited"
        string Email "inherited"
        DateTime DateCreated "inherited"
        string Phrase "password hash"
    }
    
    Group {
        int GroupId PK
        string Name
        string Description
        bool IsPublic
        DateTime DateCreated
        int UserId FK
        List~LinkItem~ LinkItems
    }
    
    LinkItem {
        int LinkItemId PK
        string Name
        string SourceLink
        string Description
        DateTime DateCreated
        DateTime LastUpdated
        int GroupId FK
    }
    
    Category {
        int CategoryId PK
        string Name
    }
    
    AppSettings {
        int AppSettingsId PK
        string FromEmail
        int UserId FK
    }
    
    LinkGenerationModel {
        string Title
        string Description
        string Url
        DateTime LastUpdated
    }
```

## Operation Result Models

```mermaid
classDiagram
    class OperationStatus~T~ {
        <<wrapper>>
        +bool IsSuccess
        +T Data
        +string Message
    }
    
    class ReturnObject~T~ {
        <<wrapper>>
        +bool HasBeenFound
        +T Data
        +string Message
    }
    
    note for OperationStatus~T~ "Used for mutation operations<br/>(Add, Update, Delete)"
    note for ReturnObject~T~ "Used for read operations<br/>(Get, Search)"
```

### User.cs
Represents a user account in the system.

**Properties**:
- `UserId` (int): Primary key
- `FullName` (string): User's full name
- `Email` (string): User's email address
- `DateCreated` (DateTime): Account creation timestamp

**Usage**:
```csharp
var user = new User
{
    FullName = "John Doe",
    Email = "john@example.com",
    DateCreated = DateTime.UtcNow
};
```

### Group.cs
Represents a collection of links organized by a user.

**Properties**:
- `GroupId` (int): Primary key
- `Name` (string): Group name
- `Description` (string): Group description
- `DateCreated` (DateTime): Creation timestamp
- `IsPublic` (bool): Public visibility flag
- `UserId` (int): Foreign key to User

**Usage**:
```csharp
var group = new Group
{
    Name = "Development Resources",
    Description = "Useful links for developers",
    IsPublic = true,
    UserId = 1,
    DateCreated = DateTime.UtcNow
};
```

### LinkItem.cs
Represents an individual link within a group.

**Properties**:
- `LinkItemId` (int): Primary key
- `Name` (string): Link display name
- `Description` (string): Link description
- `SourceLink` (string): The actual URL
- `DateCreated` (DateTime): Creation timestamp
- `LastUpdated` (DateTime): Last modification timestamp
- `GroupId` (int): Foreign key to Group

**Usage**:
```csharp
var link = new LinkItem
{
    Name = "GitHub",
    Description = "Source code hosting platform",
    SourceLink = "https://github.com",
    GroupId = 1,
    DateCreated = DateTime.UtcNow,
    LastUpdated = DateTime.UtcNow
};
```

### Category.cs
Represents a category for organizing groups.

**Properties**:
- `CategoryId` (int): Primary key
- `Name` (string): Category name

**Usage**:
```csharp
var category = new Category
{
    Name = "Technology"
};
```

### AppSettings.cs
Represents user-specific application settings.

**Properties**:
- `SettingsId` (int): Primary key
- `FromEmail` (string): User's preferred email for notifications
- `UserId` (int): Foreign key to User

**Usage**:
```csharp
var settings = new AppSettings
{
    FromEmail = "notifications@example.com",
    UserId = 1
};
```

### PhraseUser.cs
Represents a user authentication phrase (passphrase).

**Properties**:
- `Phrase` (string): Authentication phrase/password

**Usage**:
```csharp
var phraseUser = new PhraseUser
{
    Phrase = "secure-passphrase-123"
};
```

## Operation Models

### OperationModels.cs
Contains result models for operations.

#### OperationResult<T>
Generic result wrapper for operations:

**Properties**:
- `Success` (bool): Operation success flag
- `Message` (string): Status or error message
- `Data` (T): Result data
- `ErrorCode` (string): Error code if failed

**Usage**:
```csharp
public async Task<OperationResult<Group>> CreateGroupAsync(Group group)
{
    try
    {
        var groupId = await _repository.CreateAsync(group);
        group.GroupId = groupId;
        
        return new OperationResult<Group>
        {
            Success = true,
            Message = "Group created successfully",
            Data = group
        };
    }
    catch (Exception ex)
    {
        return new OperationResult<Group>
        {
            Success = false,
            Message = "Failed to create group",
            ErrorCode = "CREATE_FAILED"
        };
    }
}
```

## AI Models

### LinkGenerationModel.cs
Model for AI-generated link suggestions.

**Properties**:
- `Title` (string): Generated link title
- `Url` (string): Suggested URL
- `Description` (string): AI-generated description

**Usage**:
```csharp
var generatedLink = new LinkGenerationModel
{
    Title = "Azure Documentation",
    Url = "https://docs.microsoft.com/azure",
    Description = "Official Microsoft Azure documentation and guides"
};
```

## Relationships

### Entity Relationships
```
User 1:N Groups
User 1:1 AppSettings
Group 1:N LinkItems
Group N:M Categories (via junction table)
```

### Database Mapping
These entities map directly to database tables:
- User → Users
- Group → Groups
- LinkItem → LinkItems
- Category → Categories
- AppSettings → Settings

## Validation

### Data Annotations
Entities can include validation attributes:

```csharp
public class User
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}
```

### Custom Validation
Implement `IValidatableObject` for complex validation:

```csharp
public class Group : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult(
                "Group name is required",
                new[] { nameof(Name) }
            );
        }
        
        if (Name?.Length > 200)
        {
            yield return new ValidationResult(
                "Group name must be 200 characters or less",
                new[] { nameof(Name) }
            );
        }
    }
}
```

## Usage Patterns

### Creating Entities
```csharp
// Simple creation
var group = new Group
{
    Name = "My Links",
    Description = "Personal collection",
    IsPublic = false,
    UserId = currentUserId,
    DateCreated = DateTime.UtcNow
};

// With initialization
var link = new LinkItem
{
    Name = "Example",
    SourceLink = "https://example.com",
    GroupId = groupId,
    DateCreated = DateTime.UtcNow,
    LastUpdated = DateTime.UtcNow
};
```

### Updating Entities
```csharp
// Update properties
group.Name = "Updated Name";
group.Description = "New description";

// Update timestamp
link.LastUpdated = DateTime.UtcNow;
```

### Mapping to DTOs
```csharp
// Entity to DTO
var groupDto = new GroupDto
{
    Id = group.GroupId,
    Name = group.Name,
    Description = group.Description,
    IsPublic = group.IsPublic
};

// DTO to Entity
var group = new Group
{
    GroupId = dto.Id,
    Name = dto.Name,
    Description = dto.Description,
    IsPublic = dto.IsPublic
};
```

## Project Structure

```
MTOA.Entities/
├── MTOA.Entities.csproj
├── User.cs                  # User entity
├── Group.cs                 # Group entity
├── LinkItem.cs              # Link entity
├── Category.cs              # Category entity
├── AppSettings.cs           # Settings entity
├── PhraseUser.cs            # Authentication phrase
├── LinkGenerationModel.cs   # AI generation model
└── OperationModels.cs       # Operation result models
```

## Dependencies

This is a pure model project with minimal dependencies:
- No external NuGet packages required
- Only uses System namespaces
- May include data annotations for validation

## Best Practices

### Immutability
Consider making entities immutable after creation:
```csharp
public class LinkItem
{
    public int LinkItemId { get; init; }
    public string Name { get; init; }
    public string SourceLink { get; init; }
    
    public LinkItem WithUpdatedName(string newName)
    {
        return new LinkItem
        {
            LinkItemId = this.LinkItemId,
            Name = newName,
            SourceLink = this.SourceLink
        };
    }
}
```

### Value Objects
Use value objects for complex properties:
```csharp
public class EmailAddress
{
    public string Value { get; }
    
    public EmailAddress(string email)
    {
        if (!IsValid(email))
            throw new ArgumentException("Invalid email", nameof(email));
        Value = email;
    }
    
    private static bool IsValid(string email) => /* validation */;
}
```

### Entity Identity
Always use strongly-typed IDs when possible:
```csharp
public readonly struct GroupId
{
    public int Value { get; }
    public GroupId(int value) => Value = value;
}

public class Group
{
    public GroupId GroupId { get; set; }
}
```

## Testing

### Unit Testing Entities
```csharp
[Fact]
public void Group_Constructor_SetsPropertiesCorrectly()
{
    // Arrange & Act
    var group = new Group
    {
        Name = "Test Group",
        Description = "Test",
        IsPublic = true
    };
    
    // Assert
    Assert.Equal("Test Group", group.Name);
    Assert.True(group.IsPublic);
}

[Fact]
public void LinkItem_RequiresSourceLink()
{
    // Arrange
    var link = new LinkItem { Name = "Test" };
    
    // Act & Assert
    var context = new ValidationContext(link);
    var results = new List<ValidationResult>();
    var isValid = Validator.TryValidateObject(link, context, results, true);
    
    Assert.False(isValid);
    Assert.Contains(results, r => r.MemberNames.Contains(nameof(LinkItem.SourceLink)));
}
```

## Related Documentation
- [Data.SQL Project](../MTOA.Data.SQL/README.md) - Repository implementations
- [Interfaces Project](../MTOA.Interfaces/README.md) - Interface definitions
- [Database Schema](../../../infra/sql/diagram.md) - Database structure

## Microsoft Documentation Resources

### Domain-Driven Design and Entity Modeling
- [Design a DDD-oriented microservice](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/ddd-oriented-microservice)
- [Domain entities](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-domain-model)
- [Designing the domain model layer](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/net-core-microservice-domain-model)

### Data Annotations and Validation
- [Model validation in ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/models/validation)
- [System.ComponentModel.DataAnnotations namespace](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations)
- [Create custom validation attributes](https://learn.microsoft.com/aspnet/core/mvc/models/validation#custom-attributes)

### Data Transfer Objects (DTOs)
- [Use Data Transfer Objects (DTOs)](https://learn.microsoft.com/aspnet/web-api/overview/data/using-web-api-with-entity-framework/part-5)
- [DTO pattern](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/ddd-oriented-microservice#the-domain-model-layer)

### Entity Relationships
- [Relationships in Entity Framework Core](https://learn.microsoft.com/ef/core/modeling/relationships)
- [One-to-many relationships](https://learn.microsoft.com/ef/core/modeling/relationships/one-to-many)
- [Many-to-many relationships](https://learn.microsoft.com/ef/core/modeling/relationships/many-to-many)

### Best Practices
- [C# coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [Naming guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines)
