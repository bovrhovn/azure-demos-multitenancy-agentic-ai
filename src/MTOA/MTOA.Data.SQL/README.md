# MTOA.Data.SQL

SQL Server data access layer using Dapper for efficient database operations.

## Overview

MTOA.Data.SQL provides the data access implementation for the MTOA application using Dapper as a lightweight ORM. It implements repository patterns for all database entities and handles SQL Server connectivity.

## Purpose

This project provides:
- SQL Server database access using Dapper
- Repository implementations for all entities
- Efficient query execution with minimal overhead
- Connection string management
- Base repository with common operations

## Key Components

### Read Repositories
Located in the `Read/` folder - handle read-only operations:

#### CategoryReadRepository.cs
- Retrieve categories by ID
- List all categories
- Search categories by name
- Category existence checks

#### GroupReadRepository.cs
- Get groups by ID or user
- List groups with filtering
- Include related entities (links, categories)
- Public/private group filtering
- Search and pagination support

### General Repositories
Located in the `General/` folder - handle read/write operations:

#### GroupRepository.cs
Main repository for group management:
- Create, update, delete groups
- Add/remove links to groups
- Associate categories with groups
- Link group ownership to users
- Batch operations

#### SettingsService.cs
User settings management:
- Load user-specific settings
- Update email preferences
- Application configuration per user

#### PhraseUserService.cs
User authentication helper:
- Lookup users by phrase (password/passphrase)
- User existence validation

#### BaseRepository.cs
Base class for all repositories:
- Connection string management
- Database connection creation
- Shared utility methods

#### DapperExtensions.cs
Extension methods for Dapper:
- Custom query helpers
- Mapping utilities
- Parameter helpers

## Project Structure

```
MTOA.Data.SQL/
├── MTOA.Data.SQL.csproj
├── Read/                           # Read-only repositories
│   ├── CategoryReadRepository.cs
│   └── GroupReadRepository.cs
└── General/                        # Read-write repositories
    ├── BaseRepository.cs
    ├── DapperExtensions.cs
    ├── GroupRepository.cs
    ├── SettingsService.cs
    └── PhraseUserService.cs
```

## Repository Pattern Architecture

```mermaid
graph TB
    subgraph "Interface Layer"
        IReadRepo[IReadRepository&lt;T&gt;]
        IDataRepo[IDataRepository&lt;T&gt;]
        IGroupReadRepo[IGroupReadRepository]
        ICategoryReadRepo[ICategoryReadRepository]
        IGroupRepo[IGroupRepository]
        IUserService[IUserService]
        ISettingsService[ISettingsService]
    end
    
    subgraph "Implementation Layer - Read Repositories"
        GroupReadRepo[GroupReadRepository]
        CategoryReadRepo[CategoryReadRepository]
        
        IGroupReadRepo -.implements.-> GroupReadRepo
        ICategoryReadRepo -.implements.-> CategoryReadRepo
    end
    
    subgraph "Implementation Layer - Data Repositories"
        BaseRepo[BaseRepository&lt;T&gt;<br/>Abstract Base Class]
        GroupRepo[GroupRepository]
        
        IDataRepo -.implements.-> BaseRepo
        BaseRepo -.extended by.-> GroupRepo
        IGroupRepo -.implements.-> GroupRepo
        GroupReadRepo -.extended by.-> GroupRepo
    end
    
    subgraph "Implementation Layer - Services"
        PhraseUserSvc[PhraseUserService]
        SettingsSvc[SettingsService]
        
        IUserService -.implements.-> PhraseUserSvc
        ISettingsService -.implements.-> SettingsSvc
    end
    
    subgraph "Data Access"
        Dapper[Dapper ORM]
        SQLServer[(SQL Server<br/>Database)]
        
        GroupReadRepo --> Dapper
        CategoryReadRepo --> Dapper
        GroupRepo --> Dapper
        PhraseUserSvc --> Dapper
        SettingsSvc --> Dapper
        
        Dapper --> SQLServer
    end
    
    subgraph "Configuration"
        DataOptions[DataOptions<br/>Connection String]
        
        BaseRepo --> DataOptions
        GroupReadRepo --> DataOptions
        CategoryReadRepo --> DataOptions
        PhraseUserSvc --> DataOptions
        SettingsSvc --> DataOptions
    end
    
    style BaseRepo fill:#f9f
    style GroupReadRepo fill:#bbf
    style CategoryReadRepo fill:#bbf
    style GroupRepo fill:#bbf
    style PhraseUserSvc fill:#bfb
    style SettingsSvc fill:#bfb
```

## Dependencies

### Internal Projects
- **MTOA.Interfaces**: Repository and service interface definitions
- **MTOA.Entities**: Domain models (User, Group, LinkItem, Category, etc.)
- **MTOA.Shared**: Shared options including DataOptions

### NuGet Packages
- **Dapper**: Lightweight ORM for .NET
- **System.Data.SqlClient** or **Microsoft.Data.SqlClient**: SQL Server connectivity

## Configuration

### Connection String
Configured via `DataOptions` in `appsettings.json`:
```json
{
  "Data": {
    "ConnectionString": "Server=localhost;Database=MtoaDb;Integrated Security=true;TrustServerCertificate=true"
  }
}
```

### Using in Services
```csharp
// In Program.cs or Startup
services.AddOptions<DataOptions>()
    .Bind(configuration.GetSection(DataOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

services.AddScoped<IGroupRepository, GroupRepository>();
services.AddScoped<IGroupReadRepository, GroupReadRepository>();
services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
services.AddScoped<ISettingsService, SettingsService>();
```

## Repository Implementations

### GroupRepository
Full CRUD operations for groups:

```csharp
// Create
await groupRepository.CreateGroupAsync(group);

// Read
var group = await groupRepository.GetGroupByIdAsync(groupId);

// Update
await groupRepository.UpdateGroupAsync(group);

// Delete
await groupRepository.DeleteGroupAsync(groupId);

// Add link to group
await groupRepository.AddLinkToGroupAsync(groupId, linkId);

// Associate category
await groupRepository.AssociateCategoryAsync(groupId, categoryId);
```

### GroupReadRepository
Optimized read operations:

```csharp
// Get group with related data
var group = await groupReadRepository.GetGroupWithLinksAsync(groupId);

// List user's groups
var groups = await groupReadRepository.GetGroupsByUserAsync(userId);

// Search groups
var results = await groupReadRepository.SearchGroupsAsync("keyword");

// Get public groups only
var publicGroups = await groupReadRepository.GetPublicGroupsAsync();
```

### CategoryReadRepository
Category queries:

```csharp
// Get all categories
var categories = await categoryReadRepository.GetAllCategoriesAsync();

// Get category by ID
var category = await categoryReadRepository.GetCategoryByIdAsync(categoryId);

// Get categories for a group
var groupCategories = await categoryReadRepository.GetCategoriesForGroupAsync(groupId);
```

### SettingsService
User settings:

```csharp
// Load settings
var settings = await settingsService.GetSettingsByUserAsync(userId);

// Update settings
await settingsService.UpdateSettingsAsync(settings);
```

## Database Schema

### Tables
- **Users**: User accounts and authentication
- **Groups**: Link collections
- **LinkItems**: Individual links
- **Categories**: Organizational categories
- **Group2Categories**: Many-to-many junction table
- **Settings**: User-specific settings

### Relationships
```
Users 1:N Groups
Groups 1:N LinkItems
Groups N:M Categories (via Group2Categories)
Users 1:1 Settings
```

See `infra/sql/` for complete schema and initialization scripts.

## Dapper Usage

### Why Dapper?
- **Performance**: Near-ADO.NET performance
- **Simplicity**: Easy to understand and maintain
- **Control**: Full SQL control when needed
- **Lightweight**: Minimal overhead

### Query Examples

#### Simple Query
```csharp
using var connection = new SqlConnection(_connectionString);
var groups = await connection.QueryAsync<Group>(
    "SELECT * FROM Groups WHERE UserId = @UserId",
    new { UserId = userId }
);
```

#### Complex Query with Join
```csharp
var sql = @"
    SELECT g.*, l.*
    FROM Groups g
    LEFT JOIN LinkItems l ON g.GroupId = l.GroupId
    WHERE g.UserId = @UserId";

var groupDictionary = new Dictionary<int, Group>();
var groups = await connection.QueryAsync<Group, LinkItem, Group>(
    sql,
    (group, link) => {
        if (!groupDictionary.TryGetValue(group.GroupId, out var groupEntry)) {
            groupEntry = group;
            groupEntry.Links = new List<LinkItem>();
            groupDictionary.Add(group.GroupId, groupEntry);
        }
        if (link != null) {
            groupEntry.Links.Add(link);
        }
        return groupEntry;
    },
    new { UserId = userId },
    splitOn: "LinkItemId"
);
```

#### Insert with Return Value
```csharp
var sql = @"
    INSERT INTO Groups (Name, Description, UserId, DateCreated, IsPublic)
    OUTPUT INSERTED.GroupId
    VALUES (@Name, @Description, @UserId, @DateCreated, @IsPublic)";

var groupId = await connection.ExecuteScalarAsync<int>(sql, group);
```

#### Update
```csharp
var sql = @"
    UPDATE Groups
    SET Name = @Name, Description = @Description, IsPublic = @IsPublic
    WHERE GroupId = @GroupId";

await connection.ExecuteAsync(sql, group);
```

#### Delete
```csharp
await connection.ExecuteAsync(
    "DELETE FROM Groups WHERE GroupId = @GroupId",
    new { GroupId = groupId }
);
```

## Performance Considerations

### Connection Management
- Use `using` statements for proper disposal
- Connection pooling handled by ADO.NET
- Async operations throughout

### Query Optimization
- Parameterized queries (SQL injection prevention)
- Appropriate indexes on database tables
- Selective column fetching when possible
- Avoid N+1 query problems with joins

### Best Practices
```csharp
// Good: Single query with join
var groups = await GetGroupsWithLinksAsync(userId);

// Avoid: N+1 queries
var groups = await GetGroupsAsync(userId);
foreach (var group in groups)
{
    group.Links = await GetLinksForGroupAsync(group.GroupId); // N+1!
}
```

## Testing

### Unit Testing
Mock the repositories using interfaces:
```csharp
var mockGroupRepo = new Mock<IGroupRepository>();
mockGroupRepo
    .Setup(r => r.GetGroupByIdAsync(It.IsAny<int>()))
    .ReturnsAsync(new Group { GroupId = 1, Name = "Test" });
```

### Integration Testing
Test against a test database:
```csharp
var options = new DataOptions {
    ConnectionString = "Server=localhost;Database=MtoaDb_Test;..."
};
var repository = new GroupRepository(options);
```

## Error Handling

### Common Exceptions
- `SqlException`: Database connectivity or query errors
- `InvalidOperationException`: Sequence errors (empty results)
- `TimeoutException`: Query timeout

### Recommended Handling
```csharp
try
{
    var group = await groupRepository.GetGroupByIdAsync(id);
}
catch (SqlException ex)
{
    _logger.LogError(ex, "Database error retrieving group {GroupId}", id);
    throw new DataAccessException("Failed to retrieve group", ex);
}
```

## Security

### SQL Injection Prevention
- All queries use parameterized SQL
- Dapper handles parameter escaping
- Never concatenate user input into SQL

### Connection String Security
- Store in user secrets (development)
- Use Azure Key Vault (production)
- Never commit connection strings to source control

## Migration from EF Core

If migrating from Entity Framework Core:
- Dapper is more explicit (manual SQL)
- Better performance for complex queries
- No change tracking overhead
- Manual relationship handling

## Related Documentation
- [Database Schema](../../../infra/sql/diagram.md)
- [Interfaces Project](../MTOA.Interfaces/README.md)
- [Entities Project](../MTOA.Entities/README.md)
- [Shared Project](../MTOA.Shared/README.md)

## Microsoft Documentation Resources

### SQL Server and Azure SQL
- [SQL Server documentation](https://learn.microsoft.com/sql/sql-server/)
- [Azure SQL Database overview](https://learn.microsoft.com/azure/azure-sql/database/sql-database-paas-overview)
- [Connect to and query Azure SQL Database](https://learn.microsoft.com/azure/azure-sql/database/connect-query-content-reference-guide)
- [Azure SQL Database security](https://learn.microsoft.com/azure/azure-sql/database/security-overview)

### ADO.NET and Data Access
- [ADO.NET overview](https://learn.microsoft.com/dotnet/framework/data/adonet/ado-net-overview)
- [Retrieving and modifying data in ADO.NET](https://learn.microsoft.com/dotnet/framework/data/adonet/retrieving-and-modifying-data)
- [Connection strings in ADO.NET](https://learn.microsoft.com/dotnet/framework/data/adonet/connection-strings)
- [SQL Server and ADO.NET](https://learn.microsoft.com/dotnet/framework/data/adonet/sql/)

### Dapper ORM
- [Dapper - GitHub](https://github.com/DapperLib/Dapper)
- [Dapper Tutorial](https://dappertutorial.net/)

### Repository Pattern
- [Repository pattern with Entity Framework](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)
- [The Repository pattern](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implemenation-entity-framework-core)
- [CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)

### Security Best Practices
- [SQL injection prevention](https://learn.microsoft.com/sql/relational-databases/security/sql-injection)
- [Connection string security](https://learn.microsoft.com/dotnet/framework/data/adonet/connection-strings-and-configuration-files)
- [Azure Key Vault for secrets](https://learn.microsoft.com/azure/key-vault/general/overview)

### Performance
- [Performance tuning in Azure SQL Database](https://learn.microsoft.com/azure/azure-sql/database/performance-guidance)
- [Connection pooling in SQL Server](https://learn.microsoft.com/dotnet/framework/data/adonet/sql-server-connection-pooling)
