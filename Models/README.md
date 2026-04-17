# 📋 Models

## Overview
The Models folder contains API request/response models and configuration classes.

## Purpose
- ✅ API request validation models
- ✅ API response wrappers
- ✅ Application configuration settings

## Folder Structure

```
Models/
├── Requests/                       ← Incoming API request models
│   ├── Subjectivity/
│   │   ├── CreateSubjectivityRequest.cs
│   │   ├── UpdateSubjectivityRequest.cs
│   │   └── SubjectivityQueryRequest.cs
│   ├── SubjectivityHistory/
│   ├── SubjectivityHead/
│   ├── SubjectivityView/
│   ├── SubjectivityHistoryView/
│   ├── Tenant/
│   │   ├── CreateTenantRequest.cs
│   │   └── UpdateTenantRequest.cs
│   └── Common/
│       ├── PagedRequest.cs
│       └── FilterRequest.cs
├── Responses/                      ← API response wrappers
│   ├── ApiResponse.cs
│   ├── ApiErrorResponse.cs
│   ├── PagedResponse.cs
│   └── ValidationErrorResponse.cs
└── Configuration/                  ← Application settings
    ├── AppSettings.cs
    └── ExternalServiceSettings.cs
```

## Sub-Folders

### 📁 Requests/
**Purpose:** Models for incoming API requests

**Structure:**
- Organized by feature (Subjectivity, Tenant, etc.)
- Each feature has create, update, query request models
- Common folder for shared request models

**Example:**
```csharp
namespace GlowCoreAPI.Models.Requests.Subjectivity
{
    public class CreateSubjectivityRequest
    {
        [Required]
        [StringLength(200)]
        public string Description { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
        
        [Range(1, int.MaxValue)]
        public int TenantId { get; set; }
    }
}
```

### 📁 Responses/
**Purpose:** Standardized API response formats

**Key Classes:**

#### `ApiResponse<T>`
Standard success response wrapper
```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public T Data { get; set; }
    public string Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
```

#### `ApiErrorResponse`
Error response wrapper
```csharp
public class ApiErrorResponse
{
    public bool Success { get; set; } = false;
    public List<string> Errors { get; set; } = new();
    public string Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
```

#### `PagedResponse<T>`
Paginated data response
```csharp
public class PagedResponse<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}
```

### 📁 Configuration/
**Purpose:** Application configuration models

**Example:**
```csharp
namespace GlowCoreAPI.Models.Configuration
{
    public class AppSettings
    {
        public string DefaultTenantGuid { get; set; }
        public string ApplicationInsightsCloudRoleName { get; set; }
        public string ConnectionString { get; set; }
    }
}
```

**Registration in Program.cs:**
```csharp
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));
```

## Naming Conventions

| Component | Pattern | Example |
|-----------|---------|---------|
| Request | `{Action}{Feature}Request` | `CreateSubjectivityRequest` |
| Response | `{Feature}Response` or `Api{Type}Response` | `ApiResponse<T>` |
| Config | `{Feature}Settings` | `AppSettings` |
| Namespace | `GlowCoreAPI.Models.{Category}` | `GlowCoreAPI.Models.Requests` |

## Request Model Guidelines

### ✅ DO
```csharp
// Include data annotations for validation
public class CreateSubjectivityRequest
{
    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Valid TenantId required")]
    public int TenantId { get; set; }
}
```

### ❌ DON'T
```csharp
// Don't reuse DTOs as request models
public class CreateSubjectivityRequest : SubjectivityDto  // ❌ Bad
{
}

// Don't expose internal IDs in create requests
public class CreateSubjectivityRequest
{
    public int Id { get; set; }  // ❌ Should not be set by client
}
```

## Response Model Guidelines

### ✅ DO
```csharp
// Use generic response wrapper
public IActionResult Create(CreateSubjectivityRequest request)
{
    var result = _service.Create(request);
    return Ok(new ApiResponse<SubjectivityDto>
    {
        Success = true,
        Data = result,
        Message = "Subjectivity created successfully"
    });
}
```

### ❌ DON'T
```csharp
// Don't return raw entities
public IActionResult Create(CreateSubjectivityRequest request)
{
    var entity = _repository.Create(...);
    return Ok(entity);  // ❌ Exposing database entity
}
```

## Validation

### Data Annotations
```csharp
[Required]
[StringLength(200)]
[EmailAddress]
[Range(1, 100)]
[RegularExpression(@"^\d{3}-\d{3}-\d{4}$")]
```

### FluentValidation (Recommended)
```csharp
public class CreateSubjectivityRequestValidator : AbstractValidator<CreateSubjectivityRequest>
{
    public CreateSubjectivityRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .Length(10, 500).WithMessage("Description must be between 10 and 500 characters");
        
        RuleFor(x => x.TenantId)
            .GreaterThan(0).WithMessage("Valid TenantId is required");
    }
}
```

## Best Practices

1. **Separate Concerns** - Keep requests, responses, and config separate
2. **Validation** - Use FluentValidation for complex rules
3. **Consistency** - Use standard response wrappers
4. **Documentation** - Add XML comments for Swagger
5. **Security** - Never expose sensitive data in responses

## Related
- [Controllers](../Controllers/README.md)
- [Validators](../Validators/README.md)
- [Application Services](../GlowCoreAPI.Application/Services/README.md)
