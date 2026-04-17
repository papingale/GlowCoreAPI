# 🏗️ GlowCore API - Clean Architecture Solution

## Overview
A production-ready .NET 10 Web API built with Clean Architecture principles, featuring CQRS, dynamic JSON querying, and comprehensive business logic layers.

## 🎯 Architecture Overview

This solution follows **Clean Architecture (Onion Architecture)** with clear separation of concerns:

```
┌─────────────────────────────────────────┐
│    Presentation (GlowCoreAPI)           │  ← Controllers, Filters, Middleware
├─────────────────────────────────────────┤
│    Application Layer                    │  ← Business Logic, Services, CQRS
├─────────────────────────────────────────┤
│    Domain Layer (Core)                  │  ← Entities, Value Objects, Interfaces
├─────────────────────────────────────────┤
│    Infrastructure Layer                 │  ← Data Access, External Services
└─────────────────────────────────────────┘
```

## 📁 Solution Structure

### **1. GlowCoreAPI** (Presentation Layer)
Main Web API project containing controllers, middleware, and API configuration.

**Folder Structure:**
```
GlowCoreAPI/
├── Controllers/
│   ├── V1/                     ← Versioned API controllers
│   └── Base/                   ← Base controller abstractions
├── Models/
│   ├── Requests/               ← API request models
│   ├── Responses/              ← API response wrappers
│   └── Configuration/          ← App settings
├── Validators/                 ← Request validators (FluentValidation)
├── Filters/                    ← Exception & action filters
├── Middleware/                 ← HTTP pipeline middleware
└── DependencyInjection/        ← Service registration
```

📖 [Detailed Documentation](./Controllers/README.md)

---

### **2. GlowCoreAPI.Application** (Application Layer)
Business logic, use cases, and application services.

**Folder Structure:**
```
Application/
├── Services/                   ← Business logic services (by feature)
├── Commands/                   ← CQRS command handlers
├── Queries/                    ← CQRS query handlers
├── Interfaces/                 ← Application contracts
└── Abstractions/               ← Infrastructure abstractions
```

📖 [Detailed Documentation](./GlowCoreAPI.Application/README.md)

---

### **3. GlowCoreAPI.Domain** (Domain Layer)
Core business entities, value objects, and domain logic.

**Folder Structure:**
```
Domain/
├── Entities/                   ← Database entities
├── ValueObjects/               ← Immutable value types
├── Interfaces/                 ← Core contracts
└── Exceptions/                 ← Domain exceptions
```

📖 [Detailed Documentation](./GlowCoreAPI.Domain/README.md)

---

### **4. GlowCoreAPI.Infrastructure** (Infrastructure Layer)
Data access, repositories, external services, and infrastructure concerns.

**Folder Structure:**
```
Infrastructure/
├── Mapping/                    ← DTO ↔ Entity adapters
├── Querying/                   ← Query infrastructure
├── Persistence/                ← Database & repositories
├── ExternalServices/           ← 3rd party integrations
├── Monitoring/                 ← Health checks
└── Pagination/                 ← Paging utilities
```

📖 [Detailed Documentation](./GlowCoreAPI.Infrastructure/README.md)

---

### **5. GlowCoreAPI.Shared** (Shared Kernel)
Shared contracts, interfaces, and utilities used across layers.

**Folder Structure:**
```
Shared/
├── Contracts/Dto/              ← Shared DTOs
├── Interfaces/                 ← Shared interfaces
└── Utilities/                  ← Common utilities
```

---

### **6. GlowCoreJsonQuery** (Query Engine)
Custom JSON-based dynamic query engine for flexible data retrieval.

**Features:**
- Dynamic query building from JSON
- Support for complex filters (AND, OR, NOT, IN, LIKE, etc.)
- Field selection and projection
- Sorting and ordering
- SQL generation from JSON queries

📖 [Query Engine Documentation](./GlowCoreJsonQuery/README.md)

---

## 🚀 Getting Started

### Prerequisites
- **.NET 10 SDK**
- **SQL Server** (or configure another provider)
- **Visual Studio 2022** or **VS Code**

### Running the Application

1. **Update connection string** in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "GlowCoreAPIContext": "Server=.;Database=GlowCoreDB;Trusted_Connection=True;"
  }
}
```

2. **Run migrations** (if using EF Core Migrations):
```powershell
dotnet ef database update
```

3. **Run the application**:
```powershell
dotnet run --project GlowCoreAPI
```

4. **Access Swagger UI**:
```
https://localhost:5001/swagger
```

---

## 🔧 Configuration

### Service Registration
Services are registered using extension methods in `DependencyInjection/`:

- `AddApi()` - Controllers, filters, validators, Swagger
- `AddApplication()` - Business services, CQRS handlers
- `AddInfrastructure()` - DbContext, repositories
- `AddAdapters()` - DTO ↔ Entity mappers

**Example in `Program.cs`:**
```csharp
builder.Services
    .AddApi()
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddRepositories()
    .AddAdapters();
```

---

## 📊 Key Features

### ✅ API Versioning
Controllers support versioning via URL path:
```
/api/v1/subjectivity
/api/v2/subjectivity
```

### ✅ Dynamic JSON Querying
Query data using flexible JSON syntax:
```json
{
  "filter": {
    "and": [
      { "field": "status", "operator": "eq", "value": "Active" },
      { "field": "createdDate", "operator": "gt", "value": "2024-01-01" }
    ]
  },
  "sort": [
    { "field": "createdDate", "direction": "desc" }
  ],
  "select": "id,name,status"
}
```

### ✅ Generic CRUD Repository
Reusable repository pattern:
```csharp
ICrudRepository<SubjectivityEntity, int> repository
```

### ✅ Adapter Pattern
Clean DTO ↔ Entity mapping:
```csharp
IAdapter<SubjectivityDto, SubjectivityEntity> adapter
```

### ✅ Exception Handling
Centralized exception filters for consistent error responses

### ✅ Health Checks
Monitor application health and dependencies

---

## 🧪 Testing

### Unit Tests
Test business logic in isolation:
```csharp
[Fact]
public void SubjectivityService_Create_ShouldReturnDto()
{
    // Arrange
    var mockRepo = new Mock<ICrudRepository<SubjectivityEntity, int>>();
    var service = new SubjectivityService(mockRepo.Object);
    
    // Act
    var result = service.Create(dto);
    
    // Assert
    Assert.NotNull(result);
}
```

### Integration Tests
Test API endpoints end-to-end

---

## 📚 Documentation Index

- [Presentation Layer](./Controllers/README.md)
- [Application Layer](./GlowCoreAPI.Application/README.md)
- [Domain Layer](./GlowCoreAPI.Domain/README.md)
- [Infrastructure Layer](./GlowCoreAPI.Infrastructure/README.md)
- [Query Engine](./GlowCoreJsonQuery/README.md)
- [Migration Guide](./ARCHITECTURE_MIGRATION_GUIDE.md)

---

## 🔄 Migration Status

✅ **Folder structure created**  
✅ **Dependency injection consolidated**  
✅ **Program.cs simplified**  
⏳ **Files need manual migration** (see [Migration Guide](./ARCHITECTURE_MIGRATION_GUIDE.md))

---

## 🤝 Contributing

1. Follow Clean Architecture principles
2. Keep domain layer pure (no dependencies)
3. Use dependency injection
4. Write unit tests for business logic
5. Document public APIs

---

## 📝 License

[Your License Here]

---

## 📞 Support

For questions or issues, contact: [Your Contact Info]

---

**Last Updated:** 2026-04-17  
**Version:** 1.0.0  
**Architecture:** Clean Architecture (Onion)
