# MTOA.Interfaces

Interface definitions for repositories, services, and data access patterns in the Multi-Tenancy Orchestration Application.

## Overview

MTOA.Interfaces defines the contracts (interfaces) used throughout the MTOA application. This project follows the Dependency Inversion Principle, allowing concrete implementations to be swapped without affecting dependent code.

## Purpose

This project provides:
- Repository interface definitions
- Service interface definitions
- Data access abstractions
- AI service contracts
- Email and utility service interfaces

## Project Structure

```
MTOA.Interfaces/
├── MTOA.Interfaces.csproj
├── General/                        # General-purpose interfaces
│   ├── IDataRepository.cs          # Generic data operations
│   ├── IEmailService.cs            # Email sending
│   ├── IGroupRepository.cs         # Group management
│   ├── IReadRepository.cs          # Read-only operations
│   ├── ISettingsService.cs         # Settings management
│   └── IUserService.cs             # User operations
├── Read/                           # Read-only repositories
│   ├── ICategoryReadRepository.cs  # Category queries
│   └── IGroupReadRepository.cs     # Group queries
└── Generation/                     # AI generation services
    ├── ILinkGenerationService.cs   # Link generation
    └── IRecommendationService.cs   # AI recommendations
```

## Interface Hierarchy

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
        +GetPublicGroupsAsync() Task~List~Group~~
        +GetGroupWithLinksAsync(groupId: string) Task~ReturnObject~Group~~
    }
    
    class ICategoryReadRepository {
        <<interface>>
        +GetAllCategoriesAsync() Task~List~Category~~
        +GetCategoryByIdAsync(id: string) Task~ReturnObject~Category~~
    }
    
    class IGroupRepository {
        <<interface>>
        +AddLinkToGroupAsync(linkItem: LinkItem) Task~OperationStatus~LinkItem~~
        +RemoveLinkFromGroupAsync(groupId: string, linkId: string) Task~OperationStatus~bool~~
        +AssociateCategoryAsync(groupId: string, categoryId: string) Task~OperationStatus~bool~~
    }
    
    class IUserService {
        <<interface>>
        +GetUserByPhraseAsync(phrase: string) Task~ReturnObject~User~~
        +CreateUserAsync(user: User) Task~OperationStatus~User~~
    }
    
    class ISettingsService {
        <<interface>>
        +GetSettingsAsync(userId: string) Task~ReturnObject~AppSettings~~
        +UpdateSettingsAsync(settings: AppSettings) Task~OperationStatus~AppSettings~~
    }
    
    class IEmailService {
        <<interface>>
        +SendEmailAsync(to: string, subject: string, body: string) Task~bool~
    }
    
    class ILinkGenerationService {
        <<interface>>
        +GenerateLinksAsync(topic: string, count: int) Task~LinkGenerationModel~
    }
    
    class IRecommendationService {
        <<interface>>
        +GetRecommendationsAsync(context: string) Task~List~string~~
    }
    
    IReadRepository~T~ <|-- IDataRepository~T~ : extends
    IReadRepository~Group~ <|-- IGroupReadRepository : extends
    IReadRepository~Category~ <|-- ICategoryReadRepository : extends
    IDataRepository~Group~ <|-- IGroupRepository : extends
    
    style IReadRepository~T~ fill:#e1f5ff
    style IDataRepository~T~ fill:#ffe1e1
    style IGroupRepository fill:#e1ffe1
    style ILinkGenerationService fill:#f5e1ff
    style IRecommendationService fill:#f5e1ff
```

## Interface Implementations Map

```mermaid
graph TB
    subgraph "Interfaces (MTOA.Interfaces)"
        IReadRepo[IReadRepository&lt;T&gt;]
        IDataRepo[IDataRepository&lt;T&gt;]
        IGroupReadRepo[IGroupReadRepository]
        ICategoryReadRepo[ICategoryReadRepository]
        IGroupRepo[IGroupRepository]
        IUserService[IUserService]
        ISettingsService[ISettingsService]
        IEmailService[IEmailService]
        ILinkGenService[ILinkGenerationService]
        IRecommendService[IRecommendationService]
    end
    
    subgraph "Data.SQL Implementations"
        BaseRepo[BaseRepository&lt;T&gt;]
        GroupReadRepo[GroupReadRepository]
        CategoryReadRepo[CategoryReadRepository]
        GroupRepo[GroupRepository]
        PhraseUserService[PhraseUserService]
        SettingsService[SettingsService]
    end
    
    subgraph "Data.AI Implementations"
        LinkGenService[LinkGenerationService]
        DataRecommendService[DataRecommendationService]
    end
    
    subgraph "GeneralServices Implementations"
        AcsEmailService[AcsEmailService]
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
    
    style BaseRepo fill:#bbf
    style LinkGenService fill:#bfb
    style AcsEmailService fill:#fbb
```

## General Interfaces

### IDataRepository.cs
Generic repository interface for CRUD operations.

**Methods**:
```csharp
public interface IDataRepository<T> where T : class
{
    Task<int> CreateAsync(T entity);
    Task<T> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
```

**Usage**:
```csharp
public class LinkItemRepository : IDataRepository<LinkItem>
{
    public async Task<int> CreateAsync(LinkItem entity)
    {
        // Implementation
    }
    // ... other methods
}
```

### IGroupRepository.cs
Specific repository for group management operations.

**Methods**:
```csharp
public interface IGroupRepository
{
    Task<int> CreateGroupAsync(Group group);
    Task UpdateGroupAsync(Group group);
    Task DeleteGroupAsync(int groupId);
    Task<Group> GetGroupByIdAsync(int groupId);
    Task<IEnumerable<Group>> GetGroupsByUserAsync(int userId);
    Task AddLinkToGroupAsync(int groupId, int linkItemId);
    Task RemoveLinkFromGroupAsync(int groupId, int linkItemId);
    Task AssociateCategoryAsync(int groupId, int categoryId);
    Task RemoveCategoryAsync(int groupId, int categoryId);
}
```

**Implementation Example**:
```csharp
public class GroupRepository : IGroupRepository
{
    private readonly DataOptions _options;
    
    public GroupRepository(IOptions<DataOptions> options)
    {
        _options = options.Value;
    }
    
    public async Task<int> CreateGroupAsync(Group group)
    {
        using var connection = new SqlConnection(_options.ConnectionString);
        // Dapper implementation
    }
}
```

### IUserService.cs
User management operations.

**Methods**:
```csharp
public interface IUserService
{
    Task<User> GetUserByIdAsync(int userId);
    Task<User> GetUserByEmailAsync(string email);
    Task<int> CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task<bool> UserExistsAsync(string email);
    Task<User> AuthenticateAsync(string email, string phrase);
}
```

### ISettingsService.cs
User settings management.

**Methods**:
```csharp
public interface ISettingsService
{
    Task<AppSettings> GetSettingsByUserAsync(int userId);
    Task UpdateSettingsAsync(AppSettings settings);
    Task<bool> SettingsExistAsync(int userId);
}
```

### IEmailService.cs
Email sending operations.

**Methods**:
```csharp
public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendEmailAsync(string to, string subject, string body, bool isHtml);
    Task SendBulkEmailAsync(IEnumerable<string> recipients, string subject, string body);
}
```

## Read-Only Interfaces

### ICategoryReadRepository.cs
Read-only category queries.

**Methods**:
```csharp
public interface ICategoryReadRepository
{
    Task<Category> GetCategoryByIdAsync(int categoryId);
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<IEnumerable<Category>> GetCategoriesForGroupAsync(int groupId);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<IEnumerable<Category>> SearchCategoriesAsync(string searchTerm);
}
```

**Purpose**: Optimized read operations without modification capabilities.

### IGroupReadRepository.cs
Read-only group queries with complex data retrieval.

**Methods**:
```csharp
public interface IGroupReadRepository
{
    Task<Group> GetGroupByIdAsync(int groupId);
    Task<Group> GetGroupWithLinksAsync(int groupId);
    Task<Group> GetGroupWithCategoriesAsync(int groupId);
    Task<IEnumerable<Group>> GetGroupsByUserAsync(int userId);
    Task<IEnumerable<Group>> GetPublicGroupsAsync();
    Task<IEnumerable<Group>> SearchGroupsAsync(string searchTerm);
    Task<IEnumerable<Group>> GetGroupsByCategoryAsync(int categoryId);
    Task<int> GetLinkCountAsync(int groupId);
}
```

**Purpose**: Efficient read operations with eager loading and filtering.

## AI Generation Interfaces

### IRecommendationService.cs
AI-powered recommendation service.

**Methods**:
```csharp
public interface IRecommendationService
{
    Task<IEnumerable<Recommendation>> GetRecommendationsAsync(
        int userId,
        string context);
    
    Task<IEnumerable<Recommendation>> GetPersonalizedRecommendationsAsync(
        int userId,
        IEnumerable<string> interests);
    
    Task<Recommendation> GetSingleRecommendationAsync(
        string topic,
        string criteria);
}
```

**Implementation**: `DataRecommendationService` in MTOA.Data.AI

### ILinkGenerationService.cs
AI-powered link generation.

**Methods**:
```csharp
public interface ILinkGenerationService
{
    Task<LinkGenerationModel> GenerateLinkAsync(string topic);
    
    Task<IEnumerable<LinkGenerationModel>> GenerateLinksAsync(
        string topic,
        int count);
    
    Task<LinkGenerationModel> GenerateLinkWithContextAsync(
        string topic,
        string additionalContext);
}
```

**Implementation**: `LinkGenerationService` in MTOA.Data.AI

## Dependency Injection Registration

### Standard Registration
```csharp
// In Program.cs or Startup.cs
services.AddScoped<IGroupRepository, GroupRepository>();
services.AddScoped<IGroupReadRepository, GroupReadRepository>();
services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
services.AddScoped<IUserService, UserService>();
services.AddScoped<ISettingsService, SettingsService>();
```

### Conditional Registration
```csharp
// Different implementations based on configuration
if (configuration["DataSource"] == "SQL")
{
    services.AddScoped<IGroupRepository, SqlGroupRepository>();
}
else
{
    services.AddScoped<IGroupRepository, InMemoryGroupRepository>();
}
```

### Factory Pattern
```csharp
services.AddScoped<IGroupRepository>(provider =>
{
    var options = provider.GetRequiredService<IOptions<DataOptions>>();
    var logger = provider.GetRequiredService<ILogger<GroupRepository>>();
    return new GroupRepository(options, logger);
});
```

## Benefits of Interface-Based Design

### 1. Testability
Easy to mock for unit testing:
```csharp
var mockGroupRepo = new Mock<IGroupRepository>();
mockGroupRepo
    .Setup(r => r.GetGroupByIdAsync(1))
    .ReturnsAsync(new Group { GroupId = 1, Name = "Test" });

var service = new GroupService(mockGroupRepo.Object);
```

### 2. Flexibility
Swap implementations without changing dependent code:
```csharp
// Switch from SQL to NoSQL
services.AddScoped<IGroupRepository, CosmosDbGroupRepository>();
```

### 3. Maintainability
Clear contracts make code easier to understand and maintain.

### 4. SOLID Principles
- **Dependency Inversion**: Depend on abstractions, not concrete types
- **Interface Segregation**: Separate read and write interfaces
- **Open/Closed**: Open for extension, closed for modification

## Usage Patterns

### Constructor Injection
```csharp
public class GroupService
{
    private readonly IGroupRepository _groupRepository;
    private readonly IGroupReadRepository _groupReadRepository;
    private readonly ILogger<GroupService> _logger;
    
    public GroupService(
        IGroupRepository groupRepository,
        IGroupReadRepository groupReadRepository,
        ILogger<GroupService> logger)
    {
        _groupRepository = groupRepository;
        _groupReadRepository = groupReadRepository;
        _logger = logger;
    }
    
    public async Task<Group> GetGroupAsync(int groupId)
    {
        return await _groupReadRepository.GetGroupByIdAsync(groupId);
    }
}
```

### Multiple Implementations
```csharp
// SQL implementation
public class SqlGroupRepository : IGroupRepository { }

// In-memory implementation for testing
public class InMemoryGroupRepository : IGroupRepository { }

// Cached wrapper
public class CachedGroupRepository : IGroupRepository
{
    private readonly IGroupRepository _inner;
    private readonly IMemoryCache _cache;
    
    public CachedGroupRepository(IGroupRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }
}
```

### Repository Pattern
Interfaces follow the Repository pattern:
- Abstract data access logic
- Encapsulate query logic
- Provide a collection-like interface
- Enable unit of work patterns

## Design Considerations

### Read/Write Segregation (CQRS-lite)
Separate interfaces for reads and writes:
- `IGroupReadRepository`: Query operations
- `IGroupRepository`: Command operations

Benefits:
- Optimize queries independently
- Different caching strategies
- Potential for different data sources

### Async Operations
All repository methods are async:
```csharp
Task<T> GetByIdAsync(int id);  // Not: T GetById(int id)
```

Benefits:
- Non-blocking I/O
- Better scalability
- Modern .NET practices

### Generic Constraints
Use constraints for type safety:
```csharp
public interface IDataRepository<T> where T : class, IEntity
{
    // T must be a reference type and implement IEntity
}
```

## Testing with Interfaces

### Unit Testing
```csharp
public class GroupServiceTests
{
    [Fact]
    public async Task CreateGroup_ValidGroup_ReturnsGroupId()
    {
        // Arrange
        var mockRepo = new Mock<IGroupRepository>();
        mockRepo.Setup(r => r.CreateGroupAsync(It.IsAny<Group>()))
                .ReturnsAsync(1);
        
        var service = new GroupService(mockRepo.Object);
        var group = new Group { Name = "Test" };
        
        // Act
        var result = await service.CreateGroupAsync(group);
        
        // Assert
        Assert.Equal(1, result);
        mockRepo.Verify(r => r.CreateGroupAsync(group), Times.Once);
    }
}
```

### Integration Testing
Use real implementations:
```csharp
var options = new DataOptions {
    ConnectionString = testConnectionString
};
var repository = new GroupRepository(Options.Create(options));
```

## Related Documentation
- [Data.SQL Project](../MTOA.Data.SQL/README.md) - Repository implementations
- [Data.AI Project](../MTOA.Data.AI/README.md) - AI service implementations
- [Entities Project](../MTOA.Entities/README.md) - Domain models
- [Shared Project](../MTOA.Shared/README.md) - Shared options

## Microsoft Documentation Resources

### Dependency Inversion and Interface Design
- [Dependency inversion principle](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/architectural-principles#dependency-inversion)
- [Interface-based programming](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces)
- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)

### Repository Pattern
- [The Repository pattern](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)
- [Infrastructure persistence layer](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implemenation-entity-framework-core)

### CQRS Pattern
- [CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
- [Implement reads/queries in a CQRS microservice](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/cqrs-microservice-reads)

### Testing with Interfaces
- [Unit testing best practices](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices)
- [Moq documentation](https://github.com/moq/moq4)
- [Testing controller logic in ASP.NET Core](https://learn.microsoft.com/aspnet/core/mvc/controllers/testing)

### Design Patterns
- [Common design patterns](https://learn.microsoft.com/dotnet/standard/design-guidelines/)
- [Architectural patterns](https://learn.microsoft.com/azure/architecture/patterns/)

### Async Programming
- [Asynchronous programming patterns](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/)
- [Async return types](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/async-return-types)
