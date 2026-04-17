# 🗺️ Mapping (Adapters)

## Overview
The Mapping folder contains **Adapters** and **Field Mappers** that convert between DTOs (Application Layer) and Entities (Domain Layer).

## Purpose
- ✅ **Adapters**: Convert DTO ↔ Entity (bi-directional mapping)
- ✅ **Field Mappers**: Map DTO fields to Entity fields for querying

## Folder Structure

```
Mapping/
├── Adapter.cs                  ← Base adapter class
├── Subjectivity/
│   ├── SubjectivityAdapter.cs
│   └── SubjectivityFieldMapper.cs
├── SubjectivityHistory/
│   ├── SubjectivityHistoryAdapter.cs
│   └── SubjectivityHistoryFieldMapper.cs
├── SubjectivityHead/
│   ├── SubjectivityHeadAdapter.cs
│   └── SubjectivityHeadFieldMapper.cs
├── SubjectivityView/
│   ├── SubjectivityViewAdapter.cs
│   └── SubjectivityViewFieldMapper.cs
├── SubjectivityHistoryView/
│   ├── SubjectivityHistoryViewAdapter.cs
│   └── SubjectivityHistoryViewFieldMapper.cs
└── Tenant/
    ├── TenantAdapter.cs
    └── TenantFieldMapper.cs
```

## Adapter Pattern

### Interface
```csharp
public interface IAdapter<TDto, TEntity>
{
    TEntity ToEntity(TDto dto);
    TDto ToDto(TEntity entity);
}
```

### Implementation Example
```csharp
namespace GlowCoreAPI.Infrastructure.Mapping.Subjectivity
{
    public class SubjectivityAdapter : IAdapter<SubjectivityDto, SubjectivityEntity>
    {
        public SubjectivityEntity ToEntity(SubjectivityDto dto)
        {
            return new SubjectivityEntity
            {
                Id = dto.id,
                Description = dto.description,
                DueDate = dto.dueDate,
                Status = dto.status,
                // ... map all properties
            };
        }
        
        public SubjectivityDto ToDto(SubjectivityEntity entity)
        {
            return new SubjectivityDto
            {
                id = entity.Id,
                description = entity.Description,
                dueDate = entity.DueDate,
                status = entity.Status,
                // ... map all properties
            };
        }
    }
}
```

## Field Mapper Pattern

### Purpose
Maps DTO field names to Entity property names for dynamic querying.

### Interface
```csharp
public interface ITypedFieldMapper<TDto, TEntity>
{
    string MapFieldToPropertyPath(string fieldName);
}
```

### Implementation Example
```csharp
public class SubjectivityFieldMapper : ITypedFieldMapper<SubjectivityDto, SubjectivityEntity>
{
    public string MapFieldToPropertyPath(string fieldName)
    {
        return fieldName switch
        {
            "id" => nameof(SubjectivityEntity.Id),
            "description" => nameof(SubjectivityEntity.Description),
            "dueDate" => nameof(SubjectivityEntity.DueDate),
            "status" => nameof(SubjectivityEntity.Status),
            _ => fieldName // Default: use as-is
        };
    }
}
```

## Naming Conventions

| Component | Pattern | Example |
|-----------|---------|---------|
| Adapter | `{Feature}Adapter` | `SubjectivityAdapter` |
| Field Mapper | `{Feature}FieldMapper` | `SubjectivityFieldMapper` |
| Namespace | `GlowCoreAPI.Infrastructure.Mapping.{Feature}` | `GlowCoreAPI.Infrastructure.Mapping.Subjectivity` |

## Organization by Feature

Each feature (Subjectivity, Tenant, etc.) has its own folder containing:
- `{Feature}Adapter.cs` - DTO ↔ Entity conversion
- `{Feature}FieldMapper.cs` - Field name mapping

This keeps mapping logic colocated with related features.

## Best Practices

### ✅ DO
- Keep adapters simple (pure mapping, no logic)
- Use explicit mapping (no automapper magic)
- Handle null values appropriately
- Map all properties consistently

### ❌ DON'T
- Add business logic to adapters
- Use circular references (DTO ↔ Entity)
- Forget to update when adding new properties
- Mix presentation concerns with mapping

## Registration

Adapters are registered in `DependencyInjection/AdapterRegistration.cs`:

```csharp
services.AddScoped<IAdapter<SubjectivityDto, SubjectivityEntity>, SubjectivityAdapter>();
services.AddScoped<ITypedFieldMapper<SubjectivityDto, SubjectivityEntity>, SubjectivityFieldMapper>();
```

## Related
- [Infrastructure Layer](../README.md)
- [Application Services](../../GlowCoreAPI.Application/Services/README.md)
