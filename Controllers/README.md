# 🎮 Controllers

## Overview
Controllers handle HTTP requests, validate input, and coordinate with application services to return responses.

## Purpose
- ✅ Handle HTTP requests/responses
- ✅ Input validation
- ✅ Route requests to services
- ✅ Return appropriate HTTP status codes

## Folder Structure

```
Controllers/
├── V1/                                 ← API Version 1 controllers
│   ├── SubjectivityController.cs
│   ├── SubjectivityHistoryController.cs
│   ├── SubjectivityHeadController.cs
│   ├── SubjectivityViewController.cs
│   ├── SubjectivityHistoryViewController.cs
│   └── TenantController.cs
└── Base/                               ← Base controller abstractions
    ├── EntityBaseController.cs
    ├── BusinessObjectBaseController.cs
    ├── QueryingBaseController.cs
    ├── ViewBaseController.cs
    ├── QueryingDefinitionDataController.cs
    └── QueryingDefinitionViewController.cs
```

## Controller Types

### 1. **Standard Controllers** (V1/)
Feature-specific API endpoints

**Example:**
```csharp
namespace GlowCoreAPI.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class SubjectivityController : QueryingDefinitionDataController<SubjectivityDto, int>
    {
        public SubjectivityController(ISubjectivityService service) 
            : base(service)
        {
        }
        
        // Custom endpoints
        [HttpPost("{id}/complete")]
        public IActionResult Complete(int id)
        {
            var result = ((ISubjectivityService)service).Complete(id);
            return Ok(result);
        }
    }
}
```

### 2. **Base Controllers** (Base/)
Reusable controller logic

**Available Base Classes:**

#### `EntityBaseController<TEntity, TKey>`
Basic CRUD operations
```csharp
- GET /api/{controller}/{id}      → GetById(id)
- GET /api/{controller}            → GetAll()
- POST /api/{controller}           → Create(entity)
- PUT /api/{controller}/{id}       → Update(id, entity)
- DELETE /api/{controller}/{id}    → Delete(id)
```

#### `BusinessObjectBaseController<TDto, TKey>`
Business object CRUD with pagination
```csharp
- GET /api/{controller}/{id}                    → GetById(id)
- GET /api/{controller}?offset=0&limit=10       → GetAll(offset, limit)
- POST /api/{controller}                        → Create(dto)
- POST /api/{controller}/bulk                   → BulkCreate(dtos)
- PUT /api/{controller}/{id}                    → Update(id, dto)
- DELETE /api/{controller}/{id}                 → Delete(id)
```

#### `QueryingBaseController<TDto, TKey>`
Query operations with JSON filtering
```csharp
- POST /api/{controller}/query     → Query(queryModel, sortModel)
```

#### `QueryingDefinitionDataController<TDto, TKey>`
Full CRUD + Query + Field Selection
```csharp
- All BusinessObjectBaseController endpoints
- POST /api/{controller}/query/select   → QueryAndSelect(query, sort, fields)
```

#### `ViewBaseController<TDto>`
Read-only view operations

## API Versioning

### URL Versioning
```csharp
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class SubjectivityController : ControllerBase
```

**Example URLs:**
```
GET /api/v1/subjectivity/123
POST /api/v1/subjectivity
GET /api/v2/subjectivity  ← Future version
```

### Version Configuration
Configured in `DependencyInjection/ApiRegistration.cs`:
```csharp
services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
});
```

## Response Standards

### Success Response
```json
{
  "success": true,
  "data": { ... },
  "message": "Operation successful",
  "timestamp": "2024-04-17T10:30:00Z"
}
```

### Error Response
```json
{
  "success": false,
  "errors": ["Error message 1", "Error message 2"],
  "message": "Validation failed",
  "timestamp": "2024-04-17T10:30:00Z"
}
```

## Naming Conventions

| Component | Pattern | Example |
|-----------|---------|---------|
| Controller | `{Feature}Controller` | `SubjectivityController` |
| Action | `{Verb}{Entity}` | `CreateSubjectivity`, `GetById` |
| Route | `/api/v{version}/{controller}` | `/api/v1/subjectivity` |
| Namespace | `GlowCoreAPI.Controllers.V{Version}` | `GlowCoreAPI.Controllers.V1` |

## Best Practices

### ✅ DO
```csharp
// Thin controller - delegate to service
[HttpPost]
public IActionResult Create([FromBody] CreateSubjectivityRequest request)
{
    // Validation handled by filters
    var dto = _mapper.Map<SubjectivityDto>(request);
    var result = _service.Create(dto);
    return Created($"/api/v1/subjectivity/{result.id}", result);
}
```

### ❌ DON'T
```csharp
// Fat controller - business logic in controller
[HttpPost]
public IActionResult Create([FromBody] CreateSubjectivityRequest request)
{
    // ❌ Business logic doesn't belong here
    if (request.DueDate < DateTime.Now)
        return BadRequest("Due date cannot be in the past");
    
    // ❌ Direct database access
    var entity = new SubjectivityEntity { ... };
    _dbContext.Add(entity);
    _dbContext.SaveChanges();
    
    return Ok(entity);
}
```

## HTTP Status Codes

| Code | When to Use | Example |
|------|-------------|---------|
| 200 OK | Successful GET, PUT, DELETE | `return Ok(result);` |
| 201 Created | Successful POST | `return Created(uri, result);` |
| 204 No Content | Successful DELETE (no body) | `return NoContent();` |
| 400 Bad Request | Validation error | `return BadRequest(errors);` |
| 404 Not Found | Resource not found | `return NotFound();` |
| 500 Internal Server Error | Unhandled exception | (handled by exception filters) |

## Registration

Controllers are automatically discovered and registered via:
```csharp
builder.Services.AddControllers();
```

## Related
- [Models](../Models/README.md)
- [Filters](../Filters/README.md)
- [Application Services](../GlowCoreAPI.Application/Services/README.md)
