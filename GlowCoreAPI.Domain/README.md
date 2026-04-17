# 🎯 Domain Layer

## Overview
The Domain Layer is the heart of the application. It contains business entities, value objects, domain services, and core business rules. **This layer has NO dependencies on other layers.**

## Responsibilities
- ✅ Domain entities (database models)
- ✅ Value objects (immutable types)
- ✅ Domain interfaces (ICrudRepository, IBusinessObject)
- ✅ Domain exceptions (business rule violations)
- ✅ Domain logic (pure business rules)

## Dependencies
- **NONE** - This is the innermost layer (Clean Architecture principle)
- Only depends on .NET BCL (Base Class Library)

## Folder Structure

```
Domain/
├── Entities/               ← Database entities (aggregate roots)
│   ├── SubjectivityEntity.cs
│   ├── SubjectivityHistoryEntity.cs
│   ├── SubjectivityHeadEntity.cs
│   ├── SubjectivityViewEntity.cs
│   ├── SubjectivityHistoryViewEntity.cs
│   └── TenantEntity.cs
├── ValueObjects/           ← Immutable value types
│   └── CompoundKey.cs
├── Interfaces/             ← Core domain contracts
│   ├── IBusinessObject.cs
│   ├── IDatabaseObject.cs
│   └── ICrudRepository.cs
└── Exceptions/             ← Domain-specific exceptions
    ├── ResourceNotFoundException.cs
    ├── DataValidationException.cs
    ├── DuplicatePrimaryKeyException.cs
    ├── ForbiddenException.cs
    └── ...
```

## Key Components

### 1. Entities
Domain entities represent core business concepts with identity.

```csharp
public class SubjectivityEntity : IDatabaseObject<int>
{
    public int Id { get; set; }
    public string Description { get; set; }
    public DateTime? DueDate { get; set; }
    // ... business properties
}
```

### 2. Value Objects
Immutable objects defined by their values, not identity.

```csharp
public class CompoundKey : IEquatable<CompoundKey>
{
    public int TenantId { get; }
    public int EntityId { get; }
    // Immutable, equals by value
}
```

### 3. Domain Interfaces
Core contracts that infrastructure implements.

```csharp
public interface ICrudRepository<TEntity, TKey>
{
    TEntity Create(TEntity entity);
    TEntity GetById(TKey id);
    List<TEntity> GetAll();
    TEntity Update(TEntity entity);
    TEntity Delete(TKey id);
}
```

### 4. Domain Exceptions
Business rule violations.

```csharp
public class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}
```

## Naming Conventions

| Component | Naming Pattern | Example |
|-----------|----------------|---------|
| Entity | `{Feature}Entity` | `SubjectivityEntity` |
| Value Object | `{Concept}` | `CompoundKey` |
| Interface | `I{Concept}` | `IBusinessObject<TKey>` |
| Exception | `{Violation}Exception` | `ResourceNotFoundException` |

## Key Principles
1. **Pure domain logic** - No infrastructure, no frameworks
2. **No dependencies** - Core domain is independent
3. **Rich domain model** - Business logic in entities
4. **Immutable value objects** - Value types are readonly
5. **Domain exceptions** - Express business rule violations

## Entity Guidelines

### ✅ DO
```csharp
// Rich domain model with behavior
public class SubjectivityEntity
{
    public void MarkAsCompleted()
    {
        if (Status == "Completed")
            throw new InvalidOperationException("Already completed");
        
        Status = "Completed";
        CompletedDate = DateTime.UtcNow;
    }
}
```

### ❌ DON'T
```csharp
// Anemic model (just getters/setters)
public class SubjectivityEntity
{
    public string Status { get; set; }
    public DateTime? CompletedDate { get; set; }
}
```

## Related Documentation
- [Application Layer](../GlowCoreAPI.Application/README.md)
- [Infrastructure Layer](../GlowCoreAPI.Infrastructure/README.md)
- [Domain-Driven Design Principles](https://martinfowler.com/bliki/DomainDrivenDesign.html)
