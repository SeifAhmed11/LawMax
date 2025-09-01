# Inva.LawMax Backend

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-green.svg)](https://docs.microsoft.com/en-us/aspnet/core/)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework%20Core-8.0-orange.svg)](https://docs.microsoft.com/en-us/ef/core/)

## Quick Links
- [Architecture](#architecture-clean-architecture)
- [API Endpoints](#api-endpoints-comprehensive)
- [How to Run](#how-to-run-backend-only)

## 1. Project Overview

Inva.LawMax is a comprehensive law case management system backend built with ASP.NET Core 8 and Clean Architecture principles. The system manages three core entities: **Lawyers**, **Cases**, and **Hearings**, providing full CRUD operations with multi-tenancy support. The backend serves as a robust foundation for legal practice management, offering structured data management for legal professionals.

**Tech Stack**: .NET 8, ASP.NET Core Web API, Entity Framework Core, AutoMapper, Swagger/Swashbuckle, Serilog, Multi-tenancy middleware, Performance monitoring middleware.

## 2. Architecture (Clean Architecture)

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                            │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Controllers   │  │   Middleware    │  │   Program.cs │ │
│  │                 │  │                 │  │              │ │
│  │ • LawyerCtrl    │  │ • Performance   │  │ • DI Setup   │ │
│  │ • CaseCtrl      │  │ • MultiTenancy  │  │ • Pipeline   │ │
│  │ • HearingCtrl   │  │                 │  │ • Seeding    │ │
│  │ • TenantCtrl    │  │                 │  │              │ │
│  │ • PerformanceCtrl│ │                 │  │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                       │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │     Services    │  │      DTOs       │  │   Interfaces │ │
│  │                 │  │                 │  │              │ │
│  │ • LawyerService │  │ • LawyerDto     │  │ • ILawyerSvc │ │
│  │ • CaseService   │  │ • CreateLawyerDto│  │ • ICaseSvc   │ │
│  │ • HearingService│  │ • UpdateLawyerDto│  │ • IHearingSvc│ │
│  │                 │  │ • CaseDto        │  │              │ │
│  │                 │  │ • CreateCaseDto  │  │              │ │
│  │                 │  │ • UpdateCaseDto  │  │              │ │
│  │                 │  │ • HearingDto     │  │              │ │
│  │                 │  │ • CreateHearingDto│  │              │ │
│  │                 │  │ • UpdateHearingDto│ │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                       │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Repositories  │  │     DbContext   │  │   Extensions │ │
│  │                 │  │                 │  │              │ │
│  │ • GenericRepo   │  │ • LawMaxDbContext│ │ • InfraExt   │ │
│  │ • LawyerRepo    │  │ • DbSets        │  │ • AppExt     │ │
│  │ • CaseRepo      │  │ • Configurations│  │              │ │
│  │ • HearingRepo   │  │                 │  │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                           │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │    Entities     │  │   Interfaces    │  │   Mappings   │ │
│  │                 │  │                 │  │              │ │
│  │ • Lawyer        │  │ • IGenericRepo  │  │ • MappingProfile│ │
│  │ • Case          │  │ • ILawyerRepo   │  │              │ │
│  │ • Hearing       │  │ • ICaseRepo     │  │              │ │
│  │                 │  │ • IHearingRepo  │  │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

**Layer Responsibilities**:
- **Domain**: Entities (`Lawyer`, `Case`, `Hearing`), interfaces (`IGenericRepository<T>`), and domain logic
- **Application**: DTOs, service interfaces, service implementations, AutoMapper profiles
- **Infrastructure**: EF Core DbContext, repository implementations, database configurations
- **API**: Controllers, middleware, dependency injection setup

**Dependency Injection**: Services are registered in `Program.cs` using extension methods (`AddInfrastructureServices`, `AddApplicationServices`) that wire up repositories, services, and AutoMapper.

## 3. Domain Model

### Entities

| Entity | Property | Type | Nullable | Constraints | Indexes |
|--------|----------|------|----------|-------------|---------|
| **Lawyer** | Id | int | No | Primary Key | PK |
| | Name | string | No | Required, MaxLength(100) | |
| | Position | string | No | Required, MaxLength(50) | |
| | Mobile | string | No | Required, MaxLength(20) | |
| | Address | string | No | Required, MaxLength(200) | |
| | Cases | ICollection<Case> | Yes | Navigation Property | |
| **Case** | Id | int | No | Primary Key | PK |
| | Number | string | No | Required, MaxLength(50) | |
| | Year | int | No | Required | |
| | LitigationDegree | string | No | Required, MaxLength(100) | |
| | FinalVerdict | string | Yes | MaxLength(500) | |
| | LawyerId | int | No | Foreign Key | FK |
| | Lawyer | Lawyer | Yes | Navigation Property | |
| | Hearings | ICollection<Hearing> | Yes | Navigation Property | |
| **Hearing** | Id | int | No | Primary Key | PK |
| | Date | DateTime | No | Required | |
| | Decision | string | No | Required, MaxLength(500) | |
| | CaseId | int | No | Foreign Key | FK |
| | Case | Case | Yes | Navigation Property | |

### Relationships
- **Lawyer → Case**: One-to-Many (1:N)
- **Case → Hearing**: One-to-Many (1:N)
- **Foreign Keys**: `Case.LawyerId` → `Lawyer.Id`, `Hearing.CaseId` → `Case.Id`

## 4. Features

### CRUD Operations
- **Lawyer**: Create, Read, Update, Delete
- **Case**: Create, Read, Update, Delete + Get by Lawyer
- **Hearing**: Create, Read, Update, Delete + Get by Case

### Multi-Tenancy
- **Tenant Resolution**: Header (`X-Tenant`) or Query Parameter (`?tenant=value`)
- **Validation**: Dynamic validation against configured tenant list in `appsettings.json`
- **Fallback**: Default tenant from configuration if none provided
- **Context Flow**: Tenant stored in `HttpContext.Items["CurrentTenant"]` for downstream access

### Swagger UI
- **URL**: `https://localhost:7096/swagger`
- **Authorization**: None required (public API)
- **Testing**: Full CRUD operations with tenant headers

## 5. API Endpoints (Comprehensive)

### Lawyer Controller

| Method | Route | Request Model | Params | Response | Status Codes | Auth | Tenant |
|--------|-------|---------------|--------|----------|--------------|------|--------|
| GET | `/api/Lawyer` | - | - | `IEnumerable<LawyerDto>` | 200 | No | Optional |
| GET | `/api/Lawyer/{id}` | - | `id: int` | `LawyerDto` | 200, 404 | No | Optional |
| POST | `/api/Lawyer` | `CreateLawyerDto` | - | `LawyerDto` | 201 | No | Optional |
| PUT | `/api/Lawyer/{id}` | `UpdateLawyerDto` | `id: int` | `LawyerDto` | 200, 404 | No | Optional |
| DELETE | `/api/Lawyer/{id}` | - | `id: int` | - | 204 | No | Optional |

### Case Controller

| Method | Route | Request Model | Params | Response | Status Codes | Auth | Tenant |
|--------|-------|---------------|--------|----------|--------------|------|--------|
| GET | `/api/Case` | - | - | `IEnumerable<CaseDto>` | 200 | No | Optional |
| GET | `/api/Case/{id}` | - | `id: int` | `CaseDto` | 200, 404 | No | Optional |
| GET | `/api/Case/lawyer/{lawyerId}` | - | `lawyerId: int` | `IEnumerable<CaseDto>` | 200 | No | Optional |
| POST | `/api/Case` | `CreateCaseDto` | - | `CaseDto` | 201 | No | Optional |
| PUT | `/api/Case/{id}` | `UpdateCaseDto` | `id: int` | `CaseDto` | 200, 404 | No | Optional |
| DELETE | `/api/Case/{id}` | - | `id: int` | - | 204 | No | Optional |

### Hearing Controller

| Method | Route | Request Model | Params | Response | Status Codes | Auth | Tenant |
|--------|-------|---------------|--------|----------|--------------|------|--------|
| GET | `/api/Hearing` | - | - | `IEnumerable<HearingDto>` | 200 | No | Optional |
| GET | `/api/Hearing/{id}` | - | `id: int` | `HearingDto` | 200, 404 | No | Optional |
| GET | `/api/Hearing/case/{caseId}` | - | `caseId: int` | `IEnumerable<HearingDto>` | 200 | No | Optional |
| POST | `/api/Hearing` | `CreateHearingDto` | - | `HearingDto` | 201 | No | Optional |
| PUT | `/api/Hearing/{id}` | `UpdateHearingDto` | `id: int` | `HearingDto` | 200, 404 | No | Optional |
| DELETE | `/api/Hearing/{id}` | - | `id: int` | - | 204 | No | Optional |

### Example Requests/Responses

**Create Lawyer**
```json
POST /api/Lawyer
Headers: X-Tenant: tenant1
{
  "name": "John Doe",
  "position": "Senior Partner",
  "mobile": "0123456789",
  "address": "123 Legal Street, City"
}

Response: 201 Created
{
  "id": 1,
  "name": "John Doe",
  "position": "Senior Partner",
  "mobile": "0123456789",
  "address": "123 Legal Street, City"
}
```

**Create Case**
```json
POST /api/Case
Headers: X-Tenant: tenant1
{
  "number": "Case-2024-001",
  "year": 2024,
  "litigationDegree": "First Instance",
  "finalVerdict": "Pending",
  "lawyerId": 1
}

Response: 201 Created
{
  "id": 1,
  "number": "Case-2024-001",
  "year": 2024,
  "litigationDegree": "First Instance",
  "finalVerdict": "Pending",
  "lawyerId": 1,
  "lawyerName": "John Doe"
}
```

### cURL Examples

**Lawyer Operations**
```bash
# Create Lawyer
curl -X POST "https://localhost:7096/api/Lawyer" \
  -H "Content-Type: application/json" \
  -H "X-Tenant: tenant1" \
  -d '{
    "name": "John Doe",
    "position": "Senior Partner",
    "mobile": "0123456789",
    "address": "123 Legal Street, City"
  }'

# Get All Lawyers
curl -X GET "https://localhost:7096/api/Lawyer" \
  -H "X-Tenant: tenant1"

# Get Lawyer by ID
curl -X GET "https://localhost:7096/api/Lawyer/1" \
  -H "X-Tenant: tenant1"
```

**Case Operations**
```bash
# Create Case
curl -X POST "https://localhost:7096/api/Case" \
  -H "Content-Type: application/json" \
  -H "X-Tenant: tenant1" \
  -d '{
    "number": "Case-2024-001",
    "year": 2024,
    "litigationDegree": "First Instance",
    "finalVerdict": "Pending",
    "lawyerId": 1
  }'

# Get Cases by Lawyer
curl -X GET "https://localhost:7096/api/Case/lawyer/1" \
  -H "X-Tenant: tenant1"
```

## 6. Validation & Error Handling

### Model Validation
- **Approach**: Data Annotations (`[Required]`, `[StringLength]`)
- **Validation**: Automatic model validation by ASP.NET Core
- **Error Response**: Standard 400 Bad Request with validation details

### Error Response Contract
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["The Name field is required."],
    "Mobile": ["The Mobile field is required."]
  }
}
```

## 7. Persistence

### DbContext
- **Name**: `LawMaxDbContext`
- **DbSets**: `Lawyers`, `Cases`, `Hearings`

### EF Core Configuration
- **Conventions**: Default EF Core conventions
- **Fluent API**: Entity configurations in `OnModelCreating`
- **Cascade Rules**: 
  - `Lawyer → Case`: Restrict (prevent lawyer deletion if cases exist)
  - `Case → Hearing`: Cascade (delete hearings when case is deleted)

### Migrations Workflow
```bash
# Create migration
dotnet ef migrations add InitialCreate --project Inva.LawMax.Infrastructure --startup-project Inva.LawMax.API

# Update database
dotnet ef database update --project Inva.LawMax.Infrastructure --startup-project Inva.LawMax.API

# Drop database (if needed)
dotnet ef database drop --project Inva.LawMax.Infrastructure --startup-project Inva.LawMax.API --force
```

### Seeding Strategy
- **Location**: `Program.cs` in `SeedData` method
- **Trigger**: Runs if no lawyers exist in database
- **Data**: Sample lawyers, cases, and hearings

### Connection String
- **Name**: `DefaultConnection`
- **Location**: `appsettings.json`
- **Provider**: SQL Server LocalDB
- **Format**: `Server=(localdb)\mssqllocaldb;Database=InvaLawMax;Trusted_Connection=true;MultipleActiveResultSets=true`

## 8. Multi-Tenancy Details

### Tenant Resolver Middleware
- **Pipeline Position**: After `UseHttpsRedirection`, before `UseAuthorization`
- **Sources**: 
  - Header: `X-Tenant`
  - Query Parameter: `?tenant=value`
- **Fallback**: `appsettings.json` → `MultiTenancy:DefaultTenant` → `"default"`

### Dynamic Tenant Source
- **Configuration**: `appsettings.json` → `MultiTenancy:AllowedTenants`
- **Strict Validation**: Controlled by `MultiTenancy:UseStrictValidation` (default: false)
- **Caching**: None implemented

### Tenant Context Access
- **Storage**: `HttpContext.Items["CurrentTenant"]`
- **Access**: Available in controllers via `HttpContext.Items["CurrentTenant"]`
- **Downstream**: Passed through middleware pipeline

## 9. Configuration & Environments

### appsettings.json Configuration
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Inva.LawMax.API.Middleware.PerformanceMiddleware": "Information"
    },
    "File": {
      "Path": "logs/lawmax-{Date}.log",
      "FileSizeLimitBytes": 10485760,
      "RetainedFileCountLimit": 31
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InvaLawMax;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "MultiTenancy": {
    "DefaultTenant": "default",
    "UseStrictValidation": false,
    "AllowedTenants": [
      "tenant1", "tenant2", "tenant3", "company-a", "company-b",
      "law-firm-1", "law-firm-2", "mohamed-law-office", "ahmed-associates",
      "cairo-legal-group", "alexandria-court", "giza-lawyers",
      "mansoura-legal", "aswan-attorneys"
    ]
  }
}
```

### Environment Variables
- None consumed directly
- **Precedence**: Environment variables override appsettings.json

### appsettings.Development.json Sample
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InvaLawMax;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## 10. Mapping (AutoMapper)

### Profiles
- **Profile**: `MappingProfile` in `Inva.LawMax.Application.Mappings`
- **Purpose**: Entity ↔ DTO mapping for all entities

### Mapping Direction
- **Entity → DTO**: `Lawyer` → `LawyerDto`, `Case` → `CaseDto`, `Hearing` → `HearingDto`
- **DTO → Entity**: `CreateLawyerDto` → `Lawyer`, `UpdateLawyerDto` → `Lawyer`
- **Special Handling**: 
  - `CaseDto` ignores `LawyerName` when mapping to `Case`
  - `HearingDto` ignores `CaseNumber` when mapping to `Hearing`
  - Navigation properties ignored in DTO → Entity mappings

### Custom Resolvers
- None implemented

## 11. Caching & Performance

### Caching Strategy
- **What's Cached**: Nothing currently cached
- **Expiration**: N/A
- **Location**: N/A

### Performance Monitoring
- **Middleware**: `PerformanceMiddleware`
- **Metrics**: Request duration, status codes, tenant information
- **Logging**: 
  - Fast requests (< 500ms): Debug level
  - Medium requests (500ms - 1s): Information level
  - Slow requests (> 1s): Warning level

## 12. Authentication & Authorization

### Authentication
- **Scheme**: None implemented
- **Protected Endpoints**: None
- **Token Acquisition**: N/A

### Authorization
- **Requirements**: None
- **Testing**: All endpoints publicly accessible

## 13. Logging & Observability

### Logging Providers
- **Console**: Default ASP.NET Core logging
- **File**: Serilog with daily rolling files
- **Location**: `logs/lawmax-{Date}.log`

### Logging Levels
- **Default**: Information
- **Microsoft.AspNetCore**: Warning
- **PerformanceMiddleware**: Information

### Request Logging
- **Middleware**: `PerformanceMiddleware`
- **Information**: Method, Path, Status Code, Duration, Tenant, User Agent, IP Address
- **Correlation**: None implemented

## 14. Code Quality & Conventions

### Async/Await Usage
- **Pattern**: Consistent async/await throughout
- **Methods**: All service and controller methods are async
- **Naming**: All async methods end with `Async`

### Separation of Concerns
- **SOLID Principles**: Applied through Clean Architecture
- **Single Responsibility**: Each service handles one entity
- **Dependency Inversion**: Interfaces define contracts

### XML Documentation Comments
**Comprehensive XML documentation has been added to all important methods**:
- **Services**: All CRUD methods with `<summary>`, `<param>`, and `<returns>` tags
- **Controllers**: All HTTP endpoints with clear descriptions
- **Repositories**: All data access methods with parameter descriptions
- **Middleware**: Request processing methods with context descriptions

**Benefits**:
- Enhanced IntelliSense support
- Improved code maintainability
- Better developer experience
- Self-documenting API

### Nullable Reference Types
- **Status**: Enabled
- **Usage**: Consistent nullable annotations throughout codebase

## 15. Folder Structure

```
Inva.LawMax/
├── Inva.LawMax.Domain/
│   ├── Entities/
│   │   ├── Lawyer.cs
│   │   ├── Case.cs
│   │   └── Hearing.cs
│   └── Interfaces/
│       └── IGenericRepository.cs
├── Inva.LawMax.Application/
│   ├── DTOs/
│   │   ├── LawyerDto.cs
│   │   ├── CaseDto.cs
│   │   └── HearingDto.cs
│   ├── Interfaces/
│   │   ├── ILawyerService.cs
│   │   ├── ICaseService.cs
│   │   └── IHearingService.cs
│   ├── Services/
│   │   ├── LawyerService.cs
│   │   ├── CaseService.cs
│   │   └── HearingService.cs
│   ├── Mappings/
│   │   └── MappingProfile.cs
│   └── ApplicationServiceExtensions.cs
├── Inva.LawMax.Infrastructure/
│   ├── Data/
│   │   └── LawMaxDbContext.cs
│   ├── Repositories/
│   │   ├── GenericRepository.cs
│   │   ├── LawyerRepository.cs
│   │   ├── CaseRepository.cs
│   │   └── HearingRepository.cs
│   └── InfrastructureServiceExtensions.cs
└── Inva.LawMax.API/
    ├── Controllers/
    │   ├── LawyerController.cs
    │   ├── CaseController.cs
    │   ├── HearingController.cs
    │   ├── TenantController.cs
    │   └── PerformanceController.cs
    ├── Middleware/
    │   ├── PerformanceMiddleware.cs
    │   └── MultiTenancyMiddleware.cs
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```

## 16. How to Run (Backend Only)

### Prerequisites
- **.NET 8 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server LocalDB**: Included with Visual Studio or SQL Server Express
- **IDE**: Visual Studio 2022, VS Code, or Rider

### Commands
```bash
# Navigate to solution directory
cd Inva.LawMax

# Restore packages
dotnet restore

# Build solution
dotnet build

# Update database (creates if not exists)
dotnet ef database update --project Inva.LawMax.Infrastructure --startup-project Inva.LawMax.API

# Run the application
dotnet run --project Inva.LawMax.API

# Or with specific URLs
dotnet run --project Inva.LawMax.API --urls "https://localhost:7096;http://localhost:5274"
```

### Default URLs
- **API**: `https://localhost:7096`
- **Swagger UI**: `https://localhost:7096/swagger`
- **HTTP**: `http://localhost:5274`

## 17. Usage Examples

### Success Cases

**Create Lawyer Success**
```bash
curl -X POST "https://localhost:7096/api/Lawyer" \
  -H "Content-Type: application/json" \
  -H "X-Tenant: tenant1" \
  -d '{
    "name": "John Doe",
    "position": "Senior Partner",
    "mobile": "0123456789",
    "address": "123 Legal Street, City"
  }'

# Response: 201 Created
{
  "id": 1,
  "name": "John Doe",
  "position": "Senior Partner",
  "mobile": "0123456789",
  "address": "123 Legal Street, City"
}
```

**Get Cases by Lawyer**
```bash
curl -X GET "https://localhost:7096/api/Case/lawyer/1" \
  -H "X-Tenant: tenant1"

# Response: 200 OK
[
  {
    "id": 1,
    "number": "Case-2024-001",
    "year": 2024,
    "litigationDegree": "First Instance",
    "finalVerdict": "Pending",
    "lawyerId": 1,
    "lawyerName": "John Doe"
  }
]
```

### Error Cases

**Validation Error**
```bash
curl -X POST "https://localhost:7096/api/Lawyer" \
  -H "Content-Type: application/json" \
  -H "X-Tenant: tenant1" \
  -d '{
    "name": "",
    "position": "Senior Partner"
  }'

# Response: 400 Bad Request
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["The Name field is required."],
    "Mobile": ["The Mobile field is required."],
    "Address": ["The Address field is required."]
  }
}
```

**Not Found Error**
```bash
curl -X GET "https://localhost:7096/api/Lawyer/999" \
  -H "X-Tenant: tenant1"

# Response: 404 Not Found
```

## 18. Decisions & Trade-offs

### Why Clean Architecture
- **Separation of Concerns**: Clear boundaries between layers
- **Testability**: Easy to unit test business logic
- **Maintainability**: Changes in one layer don't affect others
- **Flexibility**: Easy to swap implementations (e.g., different databases)

### Repository Pattern
- **Choice**: Generic repository with specific repositories
- **Benefits**: Consistent data access patterns, easy testing
- **Trade-off**: Additional abstraction layer

### Notable Decisions
- **Soft Delete**: Not implemented (hard delete used)
- **Pagination**: Not implemented (returns all records)
- **Response Envelope**: Standard ASP.NET Core responses
- **Multi-Tenancy**: Header/query-based with configuration validation

