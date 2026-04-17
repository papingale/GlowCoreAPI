# 📦 Application Services

## Overview
Application services contain business logic and orchestrate domain entities, repositories, and infrastructure to implement use cases.

## Purpose
- ✅ Implement business use cases
- ✅ Orchestrate domain operations
- ✅ Coordinate transactions
- ✅ Validate business rules

## Folder Structure

```
Services/
├── Subjectivity/
│   ├── SubjectivityService.cs          ← Service implementation
│   ├── ISubjectivityService.cs         ← Service interface
│   └── SubjectivityDto.cs              ← Data transfer object
├── SubjectivityHistory/
│   ├── SubjectivityHistoryService.cs
│   ├── ISubjectivityHistoryService.cs
│   └── SubjectivityHistoryDto.cs
├── SubjectivityHead/
│   ├── SubjectivityHeadService.cs
│   ├── ISubjectivityHeadService.cs
│   └── SubjectivityHeadDto.cs
├── SubjectivityView/
│   ├── SubjectivityViewService.cs
│   ├── ISubjectivityViewService.cs
│   └── SubjectivityViewDto.cs
├── SubjectivityHistoryView/
│   ├── SubjectivityHistoryViewService.cs
│   ├── ISubjectivityHistoryViewService.cs
│   └── SubjectivityHistoryViewDto.cs
└── Tenant/
    ├── TenantService.cs
    ├── ITenantService.cs
    └── TenantDto.cs
```

## Service Structure

Each feature service folder contains:

### 1. Service Implementation (`{Feature}Service.cs`)
Contains business logic and use case implementation.

```csharp
public class SubjectivityService : QueryingDefinitionDataService<SubjectivityDto, SubjectivityEntity, int, GlowCoreAPIContext>, ISubjectivityService
{
    public SubjectivityService(
        IDbContextFactory<GlowCoreAPIContext> dbContextFactory,
        ICrudRepository<SubjectivityEntity, int> repository,
        IAdapter<SubjectivityDto, SubjectivityEntity> adapter,
        IJsonQueryService<SubjectivityDto, int> queryService)
        : base(dbContextFactory, repository, adapter, queryService)
    {
    }
    
    // Business logic methods
    public new List<SubjectivityDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
    {
        // Custom business logic
        List<SubjectivityDto> activities = base.QueryAndSort(queryModel, sortModel);
        return activities;
    }
}
```

### 2. Service Interface (`I{Feature}Service.cs`)
Defines the contract for the service.

```csharp
public interface ISubjectivityService : IQueryingDefinitionDataService<SubjectivityDto, int>
{
    // Additional methods if needed
}
```

### 3. Data Transfer Object (`{Feature}Dto.cs`)
Represents data structure for API communication.

```csharp
public class SubjectivityDto : IBusinessObject<int>
{
    public int Key
    {
        get => id;
        set => id = value;
    }
    
    public int id { get; set; }
    public string description { get; set; }
    public DateTime? dueDate { get; set; }
    public string status { get; set; }
    // ... other properties
}
```

## Service Responsibilities

### ✅ Should Include
- Business logic and rules
- Use case orchestration
- Transaction coordination
- Business validation
- Workflow management
- Domain event handling

### ❌ Should NOT Include
- Database queries (use repositories)
- DTO ↔ Entity mapping (use adapters)
- HTTP concerns (belongs in controllers)
- Infrastructure details (belongs in Infrastructure layer)

## Base Service Classes

Services typically inherit from one of these base classes:

### `QueryingDefinitionDataService<TDto, TEntity, TKey, TContext>`
Full CRUD + Query capabilities
```csharp
- Create(TDto dto)
- Update(TKey id, TDto dto)
- Delete(TKey id)
- GetById(TKey id)
- GetAll()
- QueryAndSort(IQueryModel, SortModel)
```

### `QueryingDefinitionViewService<TDto, TEntity>`
Read-only query operations for views

## Naming Conventions

| Component | Pattern | Example |
|-----------|---------|---------|
| Service | `{Feature}Service` | `SubjectivityService` |
| Interface | `I{Feature}Service` | `ISubjectivityService` |
| DTO | `{Feature}Dto` | `SubjectivityDto` |
| Namespace | `GlowCoreAPI.Application.Services.{Feature}` | `GlowCoreAPI.Application.Services.Subjectivity` |

## Registration

Services are registered in `DependencyInjection/ApplicationRegistration.cs`:

```csharp
QueryingDefinitionDataServiceRegistrator<SubjectivityDto, SubjectivityEntity, int, GlowCoreAPIContext, SubjectivityAdapter>
    .RegisterWith<ISubjectivityService, SubjectivityService, SubjectivityFieldMapper>(services);
```

This registers:
- ✅ Service interface → implementation
- ✅ Adapter (DTO ↔ Entity)
- ✅ Field mapper (for querying)
- ✅ Repository
- ✅ Query services

## Best Practices

### ✅ DO
```csharp
// Rich business logic
public SubjectivityDto CompleteSubjectivity(int id)
{
    var entity = _repository.GetById(id);
    
    // Business validation
    if (entity.Status == "Completed")
        throw new InvalidOperationException("Already completed");
    
    // Business logic
    entity.Status = "Completed";
    entity.CompletedDate = DateTime.UtcNow;
    
    var updated = _repository.Update(entity);
    return _adapter.ToDto(updated);
}
```

### ❌ DON'T
```csharp
// Anemic service (just pass-through)
public SubjectivityDto UpdateStatus(int id, string status)
{
    var entity = _repository.GetById(id);
    entity.Status = status; // No validation, no logic
    return _adapter.ToDto(_repository.Update(entity));
}
```

## Testing

Services should be unit testable:

```csharp
[Fact]
public void CompleteSubjectivity_ShouldThrow_WhenAlreadyCompleted()
{
    // Arrange
    var mockRepo = new Mock<ICrudRepository<SubjectivityEntity, int>>();
    mockRepo.Setup(r => r.GetById(1)).Returns(new SubjectivityEntity { Status = "Completed" });
    
    var service = new SubjectivityService(mockRepo.Object, ...);
    
    // Act & Assert
    Assert.Throws<InvalidOperationException>(() => service.CompleteSubjectivity(1));
}
```

## Related
- [Application Layer](../README.md)
- [Infrastructure Mapping](../../GlowCoreAPI.Infrastructure/Mapping/README.md)
- [Controllers](../../../Controllers/README.md)
