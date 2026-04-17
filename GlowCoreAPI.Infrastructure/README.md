# 🏗️ Infrastructure Layer

## Overview
The Infrastructure Layer contains implementations of interfaces defined in the Application and Domain layers. This includes data access, external services, file systems, and other infrastructure concerns.

## Responsibilities
- ✅ Database access (EF Core, repositories)
- ✅ External API clients
- ✅ File system operations
- ✅ Caching implementations
- ✅ Message queue integrations
- ✅ DTO ↔ Entity mapping (Adapters)

## Dependencies
- **Application Layer** - Implements application abstractions
- **Domain Layer** - Works with domain entities
- **External Libraries** - EF Core, HTTP clients, etc.

## Folder Structure

```
Infrastructure/
├── Mapping/                    ← DTO ↔ Entity adapters (by feature)
│   ├── Subjectivity/
│   ├── SubjectivityHistory/
│   ├── SubjectivityHead/
│   ├── SubjectivityView/
│   ├── SubjectivityHistoryView/
│   └── Tenant/
├── Querying/                   ← Query infrastructure
│   ├── JsonQuery/              ← JSON query services
│   ├── SqlQuery/               ← SQL query services
│   ├── Definitions/            ← Query definition services
│   ├── Helpers/                ← Query helper utilities
│   └── Executors/              ← Query executors
├── Persistence/                ← Data access
│   ├── DbContext/              ← EF Core DbContext
│   ├── Repositories/           ← Repository implementations
│   └── Configurations/         ← Entity configurations
├── ExternalServices/           ← 3rd party integrations
│   ├── Clients/                ← HTTP/API clients
│   ├── Configuration/          ← Service settings
│   └── Resilience/             ← Retry/circuit breaker
├── Monitoring/                 ← Health checks & monitoring
├── Pagination/                 ← Paging utilities
└── Registration/               ← Service registration helpers
```

## Key Components

### 1. Mapping (Adapters)
Converts between DTOs (Application) and Entities (Domain)

```csharp
public class SubjectivityAdapter : IAdapter<SubjectivityDto, SubjectivityEntity>
{
    public SubjectivityEntity ToEntity(SubjectivityDto dto) { }
    public SubjectivityDto ToDto(SubjectivityEntity entity) { }
}
```

### 2. Persistence
- **DbContext**: EF Core database context
- **Repositories**: Generic and specific repository implementations
- **Configurations**: Fluent API entity configurations

### 3. Querying
- **JSON Query**: Dynamic JSON-based querying
- **SQL Query**: Direct SQL query execution
- **Definitions**: Query definition and registration patterns

### 4. External Services
- HTTP clients for external APIs
- Resilience policies (retry, circuit breaker)
- Configuration models for external services

## Naming Conventions

| Component | Naming Pattern | Example |
|-----------|----------------|---------|
| Adapter | `{Feature}Adapter` | `SubjectivityAdapter` |
| Field Mapper | `{Feature}FieldMapper` | `SubjectivityFieldMapper` |
| Repository | `{Feature}Repository` or `CrudRepository<T>` | `CrudRepository<SubjectivityEntity, int>` |
| DbContext | `{Project}Context` | `GlowCoreAPIContext` |
| Client | `{Service}Client` | `NotificationServiceClient` |

## Key Principles
1. **Implements interfaces** - Never expose infrastructure details to upper layers
2. **No business logic** - Only infrastructure concerns
3. **Dependency injection** - All services registered via DI
4. **Resilience** - External calls should have retry/circuit breaker policies

## Registration
Infrastructure services are registered in `DependencyInjection/InfrastructureRegistration.cs`

## Related Documentation
- [Application Layer](../GlowCoreAPI.Application/README.md)
- [Domain Layer](../GlowCoreAPI.Domain/README.md)
- [Mapping Documentation](./Mapping/README.md)
- [Querying Documentation](./Querying/README.md)
