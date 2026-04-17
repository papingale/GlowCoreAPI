# 📘 Application Layer

## Overview
The Application Layer contains the business logic, use cases, and application services. This layer orchestrates the domain and infrastructure to implement business requirements.

## Responsibilities
- ✅ Business logic and rules
- ✅ Use case implementation (CQRS commands/queries)
- ✅ Application services
- ✅ DTO definitions
- ✅ Business validation

## Dependencies
- **Domain Layer** - Core business entities and interfaces
- **Infrastructure Abstractions** - Interfaces only, no concrete implementations

## Folder Structure

```
Application/
├── Services/               ← Domain services (business logic)
│   ├── Subjectivity/
│   ├── SubjectivityHistory/
│   ├── SubjectivityHead/
│   ├── SubjectivityView/
│   ├── SubjectivityHistoryView/
│   └── Tenant/
├── Commands/               ← CQRS command handlers
├── Queries/                ← CQRS query handlers
├── Interfaces/             ← Application service contracts
└── Abstractions/           ← Infrastructure abstractions (ITableMetadataProvider)
```

## Naming Conventions

| Component | Naming Pattern | Example |
|-----------|----------------|---------|
| Service | `{Feature}Service` | `SubjectivityService` |
| Interface | `I{Feature}Service` | `ISubjectivityService` |
| DTO | `{Feature}Dto` | `SubjectivityDto` |
| Command | `{Action}{Feature}Command` | `CreateSubjectivityCommand` |
| Query | `Get{Feature}Query` | `GetSubjectivityQuery` |

## Key Principles
1. **No direct database access** - Use repositories (from Infrastructure)
2. **No entity framework references** - Only domain entities and DTOs
3. **Business logic only** - No UI or infrastructure concerns
4. **Testable** - All services should be unit testable

## Example Service

```csharp
namespace GlowCoreAPI.Application.Services.Subjectivity
{
    public class SubjectivityService : ISubjectivityService
    {
        private readonly ICrudRepository<SubjectivityEntity, int> _repository;
        private readonly IAdapter<SubjectivityDto, SubjectivityEntity> _adapter;
        
        public SubjectivityService(
            ICrudRepository<SubjectivityEntity, int> repository,
            IAdapter<SubjectivityDto, SubjectivityEntity> adapter)
        {
            _repository = repository;
            _adapter = adapter;
        }
        
        public SubjectivityDto Create(SubjectivityDto dto)
        {
            // Business logic here
            var entity = _adapter.ToEntity(dto);
            var created = _repository.Create(entity);
            return _adapter.ToDto(created);
        }
    }
}
```

## Registration
Services are registered in `DependencyInjection/ApplicationRegistration.cs`

## Related Documentation
- [Domain Layer](../GlowCoreAPI.Domain/README.md)
- [Infrastructure Layer](../GlowCoreAPI.Infrastructure/README.md)
- [Architecture Overview](../ARCHITECTURE_MIGRATION_GUIDE.md)
