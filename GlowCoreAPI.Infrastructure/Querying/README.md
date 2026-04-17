# 🔍 Querying Infrastructure

## Overview
The Querying folder contains infrastructure for dynamic query execution, including JSON-based querying, SQL query execution, and query definition patterns.

## Purpose
- ✅ Dynamic JSON-to-SQL query conversion
- ✅ LINQ-based JSON querying
- ✅ SQL query execution
- ✅ Query definition and registration

## Folder Structure

```
Querying/
├── JsonQuery/                      ← JSON-based query services
│   ├── Linq2SqlJsonQueryService.cs
│   ├── AllRecordsJsonQueryService.cs
│   └── IJsonQueryService.cs
├── SqlQuery/                       ← SQL query services
│   ├── SqlQueryingViewService.cs
│   └── SqlQueryingBusinessObjectService.cs
├── Definitions/                    ← Query definitions
│   ├── QueryingDefinitionDataService.cs
│   ├── QueryingDefinitionViewService.cs
│   ├── JsonQueryDefinition.cs
│   ├── IJsonQueryDefinition.cs
│   ├── QueryDefinition.cs
│   └── IQueryDefinition.cs
├── Helpers/                        ← Query utilities
│   ├── JsonFilterHelper.cs
│   └── BoolByteConverter.cs
├── Executors/                      ← Query executors
│   ├── DbContextSqlQueryExecutor.cs
│   └── DynamicGuidDbContextSqlQueryExecutor.cs
└── EfTableMetadataProvider.cs     ← EF Core metadata provider
```

## Sub-Folders

### 📁 JsonQuery/
**Purpose:** Execute queries defined as JSON objects

**Key Classes:**
- `Linq2SqlJsonQueryService<TDto, TKey>` - LINQ-based JSON querying
- `AllRecordsJsonQueryService<TDto, TKey>` - Fetch all records with filtering
- `IJsonQueryService<TDto, TKey>` - JSON query interface

**Example:**
```csharp
public interface IJsonQueryService<TDto, TKey>
{
    List<TDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel);
    List<IDictionary<string, object>> QuerySortAndSelect(
        IQueryModel queryModel, 
        SortModel sortModel, 
        string fields, 
        bool distinct);
}
```

---

### 📁 SqlQuery/
**Purpose:** Direct SQL query execution

**Key Classes:**
- `SqlQueryingViewService<TDto, TEntity>` - SQL querying for views
- `SqlQueryingBusinessObjectService<TDto, TEntity>` - SQL querying for business objects

**Example:**
```csharp
public class SqlQueryingViewService<TDto, TEntity> 
    where TDto : class 
    where TEntity : class
{
    public List<TDto> ExecuteSqlQuery(string sql, params object[] parameters) { }
}
```

---

### 📁 Definitions/
**Purpose:** Query definition base classes and interfaces

**Key Classes:**
- `QueryingDefinitionDataService<TDto, TEntity, TKey, TContext>` - Base service with CRUD + Query
- `QueryingDefinitionViewService<TDto, TEntity>` - View-specific query service
- `JsonQueryDefinition<TDto>` - JSON query definition
- `QueryDefinition<TDto>` - Generic query definition

**Example:**
```csharp
public abstract class QueryingDefinitionDataService<TDto, TEntity, TKey, TContext> 
    : IQueryingDefinitionDataService<TDto, TKey>
    where TDto : class, IBusinessObject<TKey>
    where TEntity : class, IDatabaseObject<TKey>, new()
    where TContext : DbContext
{
    // CRUD operations
    public TDto Create(TDto dto) { }
    public TDto GetById(TKey id) { }
    public List<TDto> GetAll() { }
    
    // Query operations
    public List<TDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel) { }
}
```

---

### 📁 Helpers/
**Purpose:** Utility classes for querying

**Key Classes:**
- `JsonFilterHelper` - JSON filter parsing and building
- `BoolByteConverter` - Convert boolean to byte for SQL Server

**Example:**
```csharp
public static class JsonFilterHelper
{
    public static Expression<Func<T, bool>> BuildFilterExpression<T>(IQueryModel query) { }
}
```

---

### 📁 Executors/
**Purpose:** Low-level query execution

**Key Classes:**
- `DbContextSqlQueryExecutor<TEntity, TContext>` - Execute raw SQL
- `DynamicGuidDbContextSqlQueryExecutor<TEntity, TContext>` - Dynamic GUID-based queries

**Example:**
```csharp
public interface ISqlQueryExecutor<TEntity>
{
    List<TEntity> ExecuteRawSql(string sql, params object[] parameters);
}
```

---

## Query Flow

```
JSON Query Request
    ↓
IJsonQueryService
    ↓
JsonQueryDefinition (parse JSON)
    ↓
LINQ Expression Builder
    ↓
EF Core / SQL Executor
    ↓
Database
    ↓
Entity Collection
    ↓
Adapter (Entity → DTO)
    ↓
DTO Collection Response
```

## Example Usage

### JSON Query Example
```csharp
// Input JSON
{
  "filter": {
    "and": [
      { "field": "status", "operator": "eq", "value": "Active" },
      { "field": "createdDate", "operator": "gt", "value": "2024-01-01" }
    ]
  },
  "sort": [{ "field": "createdDate", "direction": "desc" }]
}

// Service usage
var queryModel = JsonQueryParser.Parse(jsonString);
var results = _queryService.QueryAndSort(queryModel, sortModel);
```

## Registration

Query services are registered in `DependencyInjection/ApplicationRegistration.cs`:

```csharp
services.AddScoped(typeof(IJsonQueryService<,>), typeof(Linq2SqlJsonQueryService<,>));
services.AddScoped(typeof(ISqlQueryExecutor<>), typeof(DbContextSqlQueryExecutor<,>));
```

## Best Practices

### ✅ DO
- Use parameterized queries (avoid SQL injection)
- Leverage EF Core for complex queries
- Cache metadata lookups
- Use appropriate executors for different scenarios

### ❌ DON'T
- Concatenate user input into SQL
- Load entire tables into memory
- Mix query logic with business logic
- Ignore performance implications

## Related
- [GlowCoreJsonQuery Engine](../../../GlowCoreJsonQuery/README.md)
- [Infrastructure Layer](../README.md)
- [Application Services](../../GlowCoreAPI.Application/Services/README.md)
