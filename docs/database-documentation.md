# Database Documentation - MTOA Multi-Tenancy

## Overview

The **MTOA** (Multi-Tenancy Orchestration Application) uses a SQL Server database to store user data, link groups, individual links, categories, and application settings. The database supports multi-tenancy patterns where each user can have their own isolated data while sharing the same database schema.

## Technology Stack

- **Database Engine**: Microsoft SQL Server (supports both local SQL Server and Azure SQL Database)
- **ORM**: Dapper (lightweight, high-performance micro-ORM)
- **Connection Management**: ADO.NET (`IDbConnection`, `SqlConnection`)
- **Migration Strategy**: SQL initialization scripts

## Database Architecture Diagram

The database architecture follows a relational model with foreign key constraints to maintain referential integrity. Below is the architecture diagram from the infrastructure folder:

**Reference**: [`infra/sql/diagram.md`](../infra/sql/diagram.md) and [`infra/sql/02-database-diagram.png`](../infra/sql/02-database-diagram.png)

### Database Schema Diagram (Mermaid)

```mermaid
classDiagram
    direction BT
    
    class Categories {
        int CategoryId PK
        nvarchar(max) Name
    }
    
    class Groups {
        int GroupId PK
        nvarchar(max) Name
        nvarchar(max) Description
        datetime DateCreated
        bit IsPublic
        int UserId FK
    }
    
    class LinkItems {
        int LinkItemId PK
        nvarchar(max) Name
        nvarchar(max) Description
        nvarchar(max) SourceLink
        datetime LastUpdated
        datetime DateCreated
        int GroupId FK
    }
    
    class Users {
        int UserId PK
        nvarchar(max) FullName
        nvarchar(max) Email
        nvarchar(max) Phrase
        datetime DateCreated
    }
    
    class Settings {
        int SettingsId PK
        nvarchar(max) FromEmail
        int UserId FK
    }
    
    class Group2Categories {
        int GroupId FK
        int CategoryId FK
    }
    
    LinkItems --> Groups : GroupId
    Groups --> Users : UserId
    Settings --> Users : UserId
    Group2Categories --> Groups : GroupId
    Group2Categories --> Categories : CategoryId
```

## Database Tables

### 1. Users Table

**Purpose**: Stores user account information for authentication and identification.

**Table Name**: `Users`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `UserId` | `int` | PRIMARY KEY, IDENTITY | Auto-incrementing user identifier |
| `FullName` | `nvarchar(max)` | NOT NULL | User's full name |
| `Email` | `nvarchar(max)` | NOT NULL | User's email address (used for login) |
| `Phrase` | `nvarchar(max)` | NOT NULL | Hashed password/passphrase for authentication |
| `DateCreated` | `datetime` | NULL | Timestamp of account creation |

**Indexes**:
- Primary Key: `Users_pk` on `UserId`

**SQL Definition**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql) (lines 39-48)

**Used By**:
- `Groups` table (FK: `UserId`)
- `Settings` table (FK: `UserId`)

**Security Notes**:
- Password is stored as hashed value in `Phrase` field
- Hashing handled by [`PasswordHash`](../src/MTOA/MTOA.Shared/PasswordHash.cs) utility

### 2. Groups Table

**Purpose**: Stores link groups/collections that organize related links together. Each group belongs to a specific user (multi-tenancy).

**Table Name**: `Groups`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `GroupId` | `int` | PRIMARY KEY, IDENTITY | Auto-incrementing group identifier |
| `Name` | `nvarchar(max)` | NOT NULL | Group name/title |
| `Description` | `nvarchar(max)` | NULL | Optional description of the group |
| `DateCreated` | `datetime` | NULL | Timestamp of group creation |
| `IsPublic` | `bit` | DEFAULT 0 | Whether the group is publicly visible (0=private, 1=public) |
| `UserId` | `int` | NOT NULL | Foreign key to `Users` table (owner of the group) |

**Indexes**:
- Primary Key: `Groups_pk` on `GroupId`

**SQL Definition**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql) (lines 10-21)

**Relationships**:
- **Parent**: `Users` (many-to-one) - Each group belongs to one user
- **Children**: `LinkItems` (one-to-many) - Each group can have multiple links
- **Many-to-Many**: `Categories` via `Group2Categories` junction table

**Multi-Tenancy**:
Groups are isolated by `UserId`, ensuring users only see their own groups (unless `IsPublic = 1`).

### 3. LinkItems Table

**Purpose**: Stores individual links/bookmarks within groups.

**Table Name**: `LinkItems`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `LinkItemId` | `int` | PRIMARY KEY, IDENTITY | Auto-incrementing link identifier |
| `Name` | `nvarchar(max)` | NOT NULL | Display name/title of the link |
| `Description` | `nvarchar(max)` | NULL | Optional description of the link content |
| `SourceLink` | `nvarchar(max)` | NOT NULL | The actual URL/hyperlink |
| `LastUpdated` | `datetime` | NULL | Timestamp of last modification |
| `DateCreated` | `datetime` | NULL | Timestamp of link creation |
| `GroupId` | `int` | NOT NULL, FK | Foreign key to `Groups` table |

**Indexes**:
- Primary Key: `LinkItems_pk` on `LinkItemId`

**Foreign Keys**:
- `LinkItems_Groups_GroupId_fk`: References `Groups(GroupId)`

**SQL Definition**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql) (lines 23-37)

**Relationships**:
- **Parent**: `Groups` (many-to-one) - Each link belongs to one group

**Notes**:
- `SourceLink` should be validated as valid URL
- `LastUpdated` tracks modification history

### 4. Categories Table

**Purpose**: Stores predefined categories for organizing groups (e.g., "Cloud Computing", "DevOps", "AI/ML").

**Table Name**: `Categories`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `CategoryId` | `int` | PRIMARY KEY, IDENTITY | Auto-incrementing category identifier |
| `Name` | `nvarchar(max)` | NOT NULL | Category name |

**Indexes**:
- Primary Key: `Categories_pk` on `CategoryId`

**SQL Definition**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql) (lines 1-8)

**Relationships**:
- **Many-to-Many**: `Groups` via `Group2Categories` junction table

**Usage**:
- Categories are used for filtering and organizing groups
- AI recommendation service suggests categories based on content

### 5. Settings Table

**Purpose**: Stores per-user application settings and preferences.

**Table Name**: `Settings`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `SettingsId` | `int` | PRIMARY KEY, IDENTITY | Auto-incrementing settings identifier |
| `FromEmail` | `nvarchar(max)` | NOT NULL | Email address for outgoing notifications |
| `UserId` | `int` | NOT NULL, FK | Foreign key to `Users` table |

**Indexes**:
- Primary Key: `Settings_pk` on `SettingsId`

**Foreign Keys**:
- `Settings_Users_UserId_fk`: References `Users(UserId)`

**SQL Definition**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql) (lines 51-61)

**Relationships**:
- **Parent**: `Users` (many-to-one) - Each settings record belongs to one user

**Notes**:
- Each user can have their own email preferences
- Future: Can be extended with additional setting fields

### 6. Group2Categories Table (Junction Table)

**Purpose**: Many-to-many relationship between Groups and Categories.

**Table Name**: `Group2Categories`

**Columns**:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `GroupId` | `int` | FK | Foreign key to `Groups` table |
| `CategoryId` | `int` | FK | Foreign key to `Categories` table |

**Foreign Keys**:
- References `Groups(GroupId)`
- References `Categories(CategoryId)`

**Composite Primary Key**: (`GroupId`, `CategoryId`)

**Relationships**:
- Allows a group to have multiple categories
- Allows a category to be applied to multiple groups

**Note**: While referenced in the diagram, this table may not be fully implemented in current initialization script.

## Entity Models (POCO Classes)

### POCO Class Relationship Diagram

```mermaid
classDiagram
    direction TB
    
    class User {
        <<abstract>>
        +string UserId
        +string FullName
        +string Email
        +DateTime DateCreated
    }
    
    class PhraseUser {
        +string Phrase
    }
    
    class Group {
        +string GroupId
        +string Name
        +string Description
        +bool IsPublic
        +DateTime DateCreated
        +User User
        +List~LinkItem~ LinkItems
    }
    
    class LinkItem {
        +string LinkItemId
        +string Name
        +string SourceLink
        +string Description
        +DateTime DateCreated
        +DateTime LastUpdated
        +Group Group
    }
    
    class Category {
        +string CategoryId
        +string Name
    }
    
    class AppSettings {
        +string AppSettingsId
        +string FromEmail
        +User User
    }
    
    class LinkGenerationModel {
        +string Title
        +string Url
        +string Description
        +DateTime LastUpdated
    }
    
    class OperationStatus~T~ {
        +bool Success
        +string Message
        +T Data
    }
    
    class ReturnObject~T~ {
        +bool HasBeenFound
        +string Message
        +T Data
    }
    
    User <|-- PhraseUser : inherits
    Group --> User : owns
    Group --> LinkItem : contains *
    LinkItem --> Group : belongs to
    AppSettings --> User : belongs to
    
    note for User "Base class for user types\nUsed for abstraction"
    note for PhraseUser "Concrete user implementation\nwith password phrase"
    note for Group "Multi-tenancy via User relationship"
    note for LinkItem "Child entity of Group"
```

### Entity Model Details

#### 1. User (Abstract Base Class)

**File**: [`src/MTOA/MTOA.Entities/User.cs`](../src/MTOA/MTOA.Entities/User.cs)

**Purpose**: Abstract base class for user entities, providing common user properties.

**Properties**:
```csharp
public abstract class User
{
    public required string UserId { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public DateTime DateCreated { get; set; }
}
```

**Design Pattern**: Template Method / Abstract Base Class for user type inheritance

**Derived Classes**:
- `PhraseUser`: Concrete implementation with password phrase authentication

#### 2. PhraseUser

**File**: [`src/MTOA/MTOA.Entities/PhraseUser.cs`](../src/MTOA/MTOA.Entities/PhraseUser.cs)

**Purpose**: User entity with passphrase-based authentication.

**Properties**:
```csharp
public class PhraseUser : User
{
    public required string Phrase { get; set; }  // Hashed password
}
```

**Usage**:
- Primary user type for authentication
- `Phrase` stores hashed password
- Maps to `Users` database table

**Authentication**: See [`PhraseUserService`](../src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs)

#### 3. Group

**File**: [`src/MTOA/MTOA.Entities/Group.cs`](../src/MTOA/MTOA.Entities/Group.cs)

**Purpose**: Represents a collection of related links owned by a user.

**Properties**:
```csharp
public class Group
{
    public required string GroupId { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; } = false;
    public DateTime DateCreated { get; set; }
    public required User User { get; set; }              // Owner
    public List<LinkItem> LinkItems { get; set; } = [];  // Contained links
}
```

**Relationships**:
- **Owner**: `User` - The user who created the group
- **Children**: `List<LinkItem>` - Links contained in this group

**Multi-Tenancy**: Groups are isolated per user via the `User` navigation property.

#### 4. LinkItem

**File**: [`src/MTOA/MTOA.Entities/LinkItem.cs`](../src/MTOA/MTOA.Entities/LinkItem.cs)

**Purpose**: Individual link/bookmark within a group.

**Properties**:
```csharp
public class LinkItem
{
    public required string LinkItemId { get; set; }
    public required string Name { get; set; }
    public required string SourceLink { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public DateTime LastUpdated { get; set; }
    public required Group Group { get; set; }  // Parent group
}
```

**Relationships**:
- **Parent**: `Group` - The group that contains this link

**Validation**:
- `SourceLink` should be a valid URL
- `Name` is required for display purposes

#### 5. Category

**File**: [`src/MTOA/MTOA.Entities/Category.cs`](../src/MTOA/MTOA.Entities/Category.cs)

**Purpose**: Category for organizing and filtering groups.

**Properties**:
```csharp
public class Category
{
    public required string CategoryId { get; set; }
    public required string Name { get; set; }
}
```

**Usage**:
- Used for filtering groups by category
- AI service generates category recommendations
- Read-only in most contexts (predefined categories)

#### 6. AppSettings

**File**: [`src/MTOA/MTOA.Entities/AppSettings.cs`](../src/MTOA/MTOA.Entities/AppSettings.cs)

**Purpose**: User-specific application settings.

**Properties**:
```csharp
public class AppSettings
{
    public required string AppSettingsId { get; set; }
    public required string FromEmail { get; set; }
    public required User User { get; set; }
}
```

**Relationships**:
- **Owner**: `User` - Settings belong to a specific user

**Usage**: Email configuration for notifications and communications.

#### 7. LinkGenerationModel

**File**: [`src/MTOA/MTOA.Entities/LinkGenerationModel.cs`](../src/MTOA/MTOA.Entities/LinkGenerationModel.cs)

**Purpose**: DTO for AI-generated link recommendations.

**Properties**:
```csharp
public class LinkGenerationModel
{
    public required string Title { get; set; }
    public required string Url { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }
}
```

**Usage**:
- Returned by `ILinkGenerationService.GetLinksAsync()`
- Represents AI-generated link suggestions
- Not persisted to database directly

#### 8. OperationStatus<T> & ReturnObject<T>

**File**: [`src/MTOA/MTOA.Entities/OperationModels.cs`](../src/MTOA/MTOA.Entities/OperationModels.cs)

**Purpose**: Generic response wrappers for repository operations.

**OperationStatus<T>**:
```csharp
public class OperationStatus<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }
}
```

**ReturnObject<T>**:
```csharp
public class ReturnObject<T>
{
    public bool HasBeenFound { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }
    
    public static ReturnObject<T> NotFound(string message) => 
        new() { HasBeenFound = false, Message = message };
}
```

**Usage**:
- Standardized response format for data operations
- Includes success status, message, and optional data payload
- Used by all repository methods

## Data Access Layer

### Connection Management

**Configuration**: [`src/MTOA/MTOA.Shared/DataOptions.cs`](../src/MTOA/MTOA.Shared/DataOptions.cs)

```csharp
public class DataOptions
{
    public const string SectionName = "Data";
    
    [Required] public string ConnectionString { get; set; }
    public string DataSource { get; set; } = "sql-local";
}
```

**Supported Data Sources**:
- `sql-local`: Local SQL Server instance
- `sql-azure`: Azure SQL Database
- `cosmosdb`: Azure Cosmos DB (planned, not yet implemented)

**Connection Setup**: [`src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs`](../src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs)

```csharp
builder.Services.AddSingleton<IDbConnection>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<DataOptions>>().Value;
    return new SqlConnection(opts.ConnectionString);
});
```

### Repository Pattern

**Base Repository**: [`src/MTOA/MTOA.Data.SQL/General/BaseRepository.cs`](../src/MTOA/MTOA.Data.SQL/General/BaseRepository.cs)

All repositories inherit from `BaseRepository<TEntity>`:

```csharp
public abstract class BaseRepository<TEntity>(IDbConnection connection) : IDataRepository<TEntity>
    where TEntity : class
{
    public required IDbConnection Connection { get; init; } = connection;
    
    public virtual Task<List<TEntity>> GetAsync() => Task.FromResult(new List<TEntity>());
    public virtual Task<List<TEntity>> SearchAsync(string searchTerm) => Task.FromResult(new List<TEntity>());
    public virtual Task<OperationStatus<TEntity>> AddAsync(TEntity entity) => throw new NotImplementedException();
    public virtual Task<OperationStatus<TEntity>> UpdateAsync(TEntity entity) => throw new NotImplementedException();
    public virtual Task<OperationStatus<TEntity>> DeleteAsync(int id) => throw new NotImplementedException();
}
```

### Repositories

#### 1. PhraseUserService

**File**: [`src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs`](../src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs)

**Interface**: [`IUserService`](../src/MTOA/MTOA.Interfaces/General/IUserService.cs)

**Purpose**: User authentication and management

**Key Methods**:
- `LoginWithEmailAsync(email, password)`: Authenticate user
- `AddAsync(user)`: Create new user
- `ExistsAsync(email)`: Check if user exists
- `GetByPhraseAsync(phrase)`: Retrieve user by passphrase

**Authentication Logic**:
```csharp
// Password hashing
var hashedPassword = PasswordHash.ComputeHash(password);

// Query with hashed password
SELECT * FROM Users WHERE Email = @email AND Phrase = @hashedPassword
```

#### 2. GroupRepository

**File**: [`src/MTOA/MTOA.Data.SQL/General/GroupRepository.cs`](../src/MTOA/MTOA.Data.SQL/General/GroupRepository.cs)

**Interface**: [`IGroupRepository`](../src/MTOA/MTOA.Interfaces/General/IGroupRepository.cs)

**Purpose**: CRUD operations for link groups

**Key Methods**:
- `GetAsync(userId)`: Get all groups for a user (multi-tenancy)
- `AddAsync(group)`: Create new group
- `UpdateAsync(group)`: Update existing group
- `DeleteAsync(id)`: Delete group and associated links

**Multi-Tenancy Query**:
```sql
SELECT * FROM Groups WHERE UserId = @userId
```

#### 3. CategoryReadRepository

**File**: [`src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs`](../src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs)

**Interface**: [`ICategoryReadRepository`](../src/MTOA/MTOA.Interfaces/Read/ICategoryReadRepository.cs)

**Purpose**: Read-only access to categories

**Key Methods**:
- `GetAsync()`: Get all categories
- `SearchAsync(searchTerm)`: Search categories by name

**Example Query**:
```sql
SELECT * FROM Categories WHERE Name LIKE '%' + @searchTerm + '%'
```

#### 4. SettingsService

**File**: [`src/MTOA/MTOA.Data.SQL/General/SettingsService.cs`](../src/MTOA/MTOA.Data.SQL/General/SettingsService.cs)

**Interface**: [`ISettingsService`](../src/MTOA/MTOA.Interfaces/General/ISettingsService.cs)

**Purpose**: Manage user application settings

**Key Methods**:
- `GetSettingsAsync(userId)`: Get settings for user
- `AddAsync(settings)`: Create new settings
- `UpdateAsync(settings)`: Update existing settings

### Dapper Usage

**Extension Methods**: [`src/MTOA/MTOA.Data.SQL/General/DapperExtensions.cs`](../src/MTOA/MTOA.Data.SQL/General/DapperExtensions.cs)

**Common Dapper Patterns**:

1. **Query Single**:
   ```csharp
   var user = await connection.QuerySingleOrDefaultAsync<PhraseUser>(
       "SELECT * FROM Users WHERE Email = @email",
       new { email }
   );
   ```

2. **Query Multiple**:
   ```csharp
   var groups = await connection.QueryAsync<Group>(
       "SELECT * FROM Groups WHERE UserId = @userId",
       new { userId }
   );
   ```

3. **Execute**:
   ```csharp
   var rows = await connection.ExecuteAsync(
       "INSERT INTO Groups (Name, Description, UserId, DateCreated, IsPublic) VALUES (@Name, @Description, @UserId, @DateCreated, @IsPublic)",
       group
   );
   ```

4. **Transaction Support**:
   ```csharp
   using var transaction = connection.BeginTransaction();
   try
   {
       await connection.ExecuteAsync(sql1, param1, transaction);
       await connection.ExecuteAsync(sql2, param2, transaction);
       transaction.Commit();
   }
   catch
   {
       transaction.Rollback();
       throw;
   }
   ```

## Database Initialization

### Initialization Script

**File**: [`infra/sql/01-initialization.sql`](../infra/sql/01-initialization.sql)

**Purpose**: Creates database schema with all tables and constraints.

**Execution Order**:
1. Create `Categories` table
2. Create `Groups` table
3. Create `LinkItems` table with FK to `Groups`
4. Create `Users` table
5. Create `Settings` table with FK to `Users`

**Notes**:
- Uses `IDENTITY` for auto-incrementing primary keys
- Defines foreign key constraints for referential integrity
- Uses `nvarchar(max)` for flexible string storage

### Running the Script

**Manual Execution**:
```bash
sqlcmd -S localhost -d MTOADb -i infra/sql/01-initialization.sql
```

**Via SQL Server Management Studio**:
1. Open `01-initialization.sql`
2. Connect to database
3. Execute script (F5)

**Connection String Setup**:
```json
{
  "Data": {
    "ConnectionString": "Server=localhost;Database=MTOADb;Integrated Security=true;TrustServerCertificate=true;",
    "DataSource": "sql-local"
  }
}
```

## Multi-Tenancy Implementation

### Tenant Isolation Strategy

**Approach**: Shared database with tenant isolation via `UserId` column

**Benefits**:
- Simple implementation
- Cost-effective (single database)
- Easy to query across tenants for admin purposes

**Isolation Points**:

1. **Groups**: Filtered by `UserId`
   ```sql
   WHERE UserId = @currentUserId
   ```

2. **LinkItems**: Isolated via parent `Group`
   ```sql
   WHERE GroupId IN (SELECT GroupId FROM Groups WHERE UserId = @currentUserId)
   ```

3. **Settings**: Direct `UserId` filter
   ```sql
   WHERE UserId = @currentUserId
   ```

### Public Groups Feature

Groups can be marked as `IsPublic = 1` to allow cross-tenant visibility:

```sql
-- User's own groups + public groups
SELECT * FROM Groups 
WHERE UserId = @currentUserId OR IsPublic = 1
```

## Security Considerations

### 1. Password Storage

**Implementation**: [`src/MTOA/MTOA.Shared/PasswordHash.cs`](../src/MTOA/MTOA.Shared/PasswordHash.cs)

- Passwords never stored in plain text
- Salted hash algorithm
- Secure comparison to prevent timing attacks

### 2. SQL Injection Prevention

- All queries use parameterized queries via Dapper
- No string concatenation for SQL construction
- User input sanitized through parameters

**Example**:
```csharp
// SAFE - Parameterized
await connection.QueryAsync<User>("SELECT * FROM Users WHERE Email = @email", new { email });

// UNSAFE - String concatenation (NOT USED)
// await connection.QueryAsync<User>($"SELECT * FROM Users WHERE Email = '{email}'");
```

### 3. Connection String Security

- Connection strings stored in configuration files (not in code)
- Use environment variables or Azure Key Vault in production
- `appsettings.Development.json` excluded from source control

### 4. Data Access Authorization

- Repository methods receive `userId` parameter
- Queries filtered by user context
- No cross-tenant data access without explicit `IsPublic` flag

## Performance Optimization

### 1. Indexes

**Current Indexes**:
- Primary keys on all tables (automatic)
- Recommend adding: Index on `Groups.UserId` for faster tenant filtering

**Suggested Index**:
```sql
CREATE INDEX IX_Groups_UserId ON Groups(UserId);
CREATE INDEX IX_LinkItems_GroupId ON LinkItems(GroupId);
CREATE INDEX IX_Settings_UserId ON Settings(UserId);
```

### 2. Connection Pooling

Enabled by default in ADO.NET:
```
"Server=localhost;Database=MTOADb;Integrated Security=true;Max Pool Size=100;"
```

### 3. Dapper Performance

- Dapper provides near-raw ADO.NET performance
- No heavy ORM overhead (unlike Entity Framework)
- Efficient result materialization

### 4. Query Optimization

**Best Practices**:
- Select only needed columns (avoid `SELECT *` in production)
- Use indexed columns in WHERE clauses
- Limit result sets with pagination
- Cache frequently accessed data (categories)

## Backup and Recovery

### Backup Strategy

**Recommended Approach**:

1. **Automated Backups** (SQL Server):
   ```sql
   BACKUP DATABASE MTOADb 
   TO DISK = 'C:\Backups\MTOADb_Full.bak' 
   WITH FORMAT, INIT;
   ```

2. **Azure SQL Database**:
   - Automatic backups (7-35 days retention)
   - Point-in-time restore
   - Geo-replication support

### Disaster Recovery

**Recovery Point Objective (RPO)**: 15 minutes (with proper backup schedule)

**Recovery Time Objective (RTO)**: < 1 hour (depends on database size)

## Migration Strategy

### Schema Changes

**Recommended Approach**:

1. Create versioned migration scripts:
   - `02-add-new-table.sql`
   - `03-add-column.sql`

2. Track applied migrations in database:
   ```sql
   CREATE TABLE SchemaVersions (
       Version INT PRIMARY KEY,
       AppliedDate DATETIME,
       Description NVARCHAR(255)
   );
   ```

3. Apply migrations in order during deployment

### Data Migration

For moving between data sources (SQL to Cosmos DB):

1. Export data via Dapper
2. Transform to target format
3. Import using target-specific SDK
4. Validate data integrity
5. Switch connection string

## Monitoring and Diagnostics

### Query Logging

Enable via OpenTelemetry (included in ServiceDefaults):
- Query duration tracking
- Slow query detection
- Connection pool metrics

### Health Checks

Database health check example:
```csharp
builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString, "SELECT 1", name: "sql-server");
```

Endpoint: `GET /health`

## Additional Resources

- [Entity Models (API Documentation)](./api-documentation.md#entity-models)
- [Web Application Data Services](./web-documentation.md#data-services-frontend-specific)
- [SQL Server Documentation](https://learn.microsoft.com/sql/sql-server/)
- [Azure SQL Database Documentation](https://learn.microsoft.com/azure/azure-sql/)
- [Dapper Documentation](https://github.com/DapperLib/Dapper)
- [Multi-Tenancy Patterns](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)

## Database Objects Summary

| Object | Type | Purpose | Multi-Tenant |
|--------|------|---------|--------------|
| `Users` | Table | User accounts | N/A (tenant owners) |
| `Groups` | Table | Link collections | Yes (via UserId) |
| `LinkItems` | Table | Individual links | Yes (via Group) |
| `Categories` | Table | Group categories | No (shared) |
| `Settings` | Table | User settings | Yes (via UserId) |
| `Group2Categories` | Table | Group-Category mapping | Implicit (via GroupId) |
