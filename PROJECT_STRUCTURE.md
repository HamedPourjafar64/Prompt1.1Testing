# AuthService - Project Structure

## Overview
Complete Clean Architecture + CQRS microservice generated on 2025-10-23.

## Solution Structure

```
AuthService/
├── src/
│   ├── AuthService.Domain/              # Domain Layer (Core Business Logic)
│   │   ├── Common/
│   │   │   ├── BaseEntity.cs           # Base entity with audit and soft-delete
│   │   │   ├── IAuditableEntity.cs     # Audit tracking interface
│   │   │   └── ISoftDeletable.cs       # Soft delete interface
│   │   └── AuthService.Domain.csproj
│   │
│   ├── AuthService.Application/         # Application Layer (Use Cases)
│   │   ├── Common/
│   │   │   ├── Behaviors/
│   │   │   │   ├── LoggingBehavior.cs
│   │   │   │   ├── ValidationBehavior.cs
│   │   │   │   ├── PerformanceBehavior.cs
│   │   │   │   └── TransactionBehavior.cs
│   │   │   ├── Exceptions/
│   │   │   │   ├── ValidationException.cs
│   │   │   │   ├── NotFoundException.cs
│   │   │   │   └── BadRequestException.cs
│   │   │   ├── Interfaces/
│   │   │   │   ├── IApplicationDbContext.cs
│   │   │   │   ├── IDateTime.cs
│   │   │   │   └── ICurrentUserService.cs
│   │   │   ├── Models/
│   │   │   │   ├── Result.cs
│   │   │   │   └── PaginatedList.cs
│   │   │   └── Extensions/            # (Empty, ready for extensions)
│   │   ├── Features/                  # (Empty, ready for CQRS features)
│   │   ├── AssemblyMarker.cs
│   │   └── AuthService.Application.csproj
│   │
│   ├── AuthService.Infrastructure/      # Infrastructure Layer (External Concerns)
│   │   ├── Persistence/
│   │   │   ├── AuthServiceDbContext.cs # EF Core DbContext
│   │   │   ├── Configurations/        # (Empty, ready for entity configs)
│   │   │   ├── Migrations/            # (Empty, ready for migrations)
│   │   │   └── Repositories/          # (Empty, ready for repositories)
│   │   ├── Services/
│   │   │   ├── DateTimeService.cs
│   │   │   └── CurrentUserService.cs
│   │   ├── Caching/
│   │   │   ├── CacheService.cs        # (Placeholder for Redis)
│   │   │   └── CacheKeys.cs
│   │   ├── MessageBroker/             # (Empty, ready for Kafka)
│   │   └── AuthService.Infrastructure.csproj
│   │
│   ├── AuthService.Api/                # Presentation Layer (API)
│   │   ├── Controllers/
│   │   │   ├── HealthController.cs
│   │   │   └── v1/                    # (Empty, ready for v1 controllers)
│   │   ├── Middleware/
│   │   │   ├── ExceptionHandlingMiddleware.cs
│   │   │   └── RequestLoggingMiddleware.cs
│   │   ├── Filters/
│   │   │   └── ValidationFilter.cs
│   │   ├── Extensions/                # (Empty, ready for DI extensions)
│   │   ├── Properties/
│   │   │   └── launchSettings.json
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── AuthService.Api.csproj
│   │
│   └── AuthService.sln                 # Solution file
│
├── .claude/
│   └── context.json                    # Project metadata
├── .gitignore
├── .gitattributes
├── README.md
└── PROJECT_STRUCTURE.md                # This file
```

## Layer Dependencies

```
┌─────────────────────────────────────┐
│        AuthService.Api              │  ← HTTP Layer
│  (Controllers, Middleware, Filters) │
└───────────────┬─────────────────────┘
                │
                ├──────────────────────────────┐
                │                              │
                ▼                              ▼
┌───────────────────────────┐  ┌──────────────────────────────┐
│ AuthService.Application   │  │  AuthService.Infrastructure  │
│ (CQRS, Behaviors, DTOs)   │  │  (DbContext, Services)       │
└─────────────┬─────────────┘  └──────────────┬───────────────┘
              │                               │
              │                               │
              └───────────┬───────────────────┘
                          │
                          ▼
              ┌───────────────────────┐
              │  AuthService.Domain   │  ← Core Layer (No Dependencies)
              │  (Entities, Interfaces)│
              └───────────────────────┘
```

## Technology Stack

### Core Frameworks
- **.NET 8** - Latest LTS version
- **ASP.NET Core 8** - Web API framework
- **Entity Framework Core 8.0.10** - ORM
- **Npgsql 8.0.10** - PostgreSQL provider

### Libraries & Packages
- **MediatR 12.4.1** - CQRS implementation
- **FluentValidation 11.10.0** - Validation
- **AutoMapper 13.0.1** - Object mapping
- **Swashbuckle 6.8.1** - OpenAPI/Swagger

### Database
- **PostgreSQL** (Port: 5432)
- Database: `AuthServiceDb`

### API Configuration
- **Port**: 5081 (HTTP), 5082 (HTTPS)
- **API Versioning**: v1
- **Health Check**: `/health`
- **Swagger UI**: `/swagger`

## Key Features Implemented

### 1. Clean Architecture
- ✅ Domain-driven design
- ✅ Dependency inversion
- ✅ Separation of concerns
- ✅ No circular dependencies

### 2. CQRS Pattern
- ✅ MediatR pipeline
- ✅ Command/Query separation (ready)
- ✅ Pipeline behaviors:
  - Logging
  - Validation
  - Performance monitoring
  - Transaction management

### 3. Entity Management
- ✅ Base entity with:
  - Unique ID (Guid)
  - Audit fields (CreatedAt, CreatedBy, UpdatedAt, UpdatedBy)
  - Soft delete (IsDeleted, DeletedAt, DeletedBy)
- ✅ Global query filters for soft-deleted entities

### 4. API Features
- ✅ Exception handling middleware
- ✅ Request logging middleware
- ✅ Model validation filter
- ✅ CORS configuration
- ✅ Health checks with database connectivity
- ✅ Swagger/OpenAPI documentation
- ✅ API versioning

### 5. Infrastructure
- ✅ DbContext with audit tracking
- ✅ Automatic audit field population
- ✅ Automatic soft delete handling
- ✅ Transaction support
- ✅ Current user service
- ✅ Date/time service

## File Count Summary
- **C# Files**: 27
- **Project Files**: 4
- **Configuration Files**: 3
- **Documentation**: 3

## Next Steps for Development

### Phase 1: Core Entities
1. Add entity models to Domain layer
2. Create entity configurations in Infrastructure
3. Generate and run database migrations

### Phase 2: Features
1. Create CQRS commands in Application/Features
2. Create CQRS queries in Application/Features
3. Add FluentValidation validators
4. Add AutoMapper profiles
5. Create API controllers

### Phase 3: Testing
1. Add unit test project
2. Add integration test project
3. Write tests for behaviors
4. Write tests for commands/queries

### Phase 4: Advanced Features
1. Implement JWT authentication
2. Add role-based authorization
3. Integrate Redis caching
4. Add Kafka message broker
5. Implement API rate limiting

## Validation Checklist

### Project Structure
- ✅ All 4 projects created
- ✅ Solution file configured
- ✅ Project references correct
- ✅ Folder structure complete

### Code Quality
- ✅ File-scoped namespaces
- ✅ Nullable reference types enabled
- ✅ XML documentation comments
- ✅ Async/await patterns
- ✅ CancellationToken support

### Configuration
- ✅ launchSettings.json (Port 5081/5082)
- ✅ appsettings.json (PostgreSQL connection)
- ✅ appsettings.Development.json
- ✅ .gitignore (.NET standard)

### Architecture
- ✅ Clean Architecture layers
- ✅ CQRS structure
- ✅ MediatR behaviors
- ✅ Exception handling
- ✅ Audit tracking
- ✅ Soft delete

## Build & Run Instructions

### Prerequisites
```bash
# Verify .NET 8 SDK installed
dotnet --version  # Should be 8.x.x
```

### Database Setup
```bash
# Using Docker
docker run -d \
  --name authservice-db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=AuthServiceDb \
  -p 5432:5432 \
  postgres:16
```

### Build & Run
```bash
# Restore packages
cd src
dotnet restore

# Build solution
dotnet build

# Run API
cd AuthService.Api
dotnet run

# API will be available at:
# - http://localhost:5081
# - https://localhost:5082
```

### Verify Installation
```bash
# Health check
curl http://localhost:5081/health

# Swagger UI
open http://localhost:5081/swagger
```

## Database Migrations

### Create Migration
```bash
cd src/AuthService.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../AuthService.Api
```

### Apply Migration
```bash
dotnet ef database update --startup-project ../AuthService.Api
```

## Package Versions (Latest as of October 2025)

| Package | Version | Purpose |
|---------|---------|---------|
| MediatR | 12.4.1 | CQRS implementation |
| FluentValidation | 11.10.0 | Input validation |
| AutoMapper | 13.0.1 | Object mapping |
| EF Core | 8.0.10 | ORM |
| Npgsql | 8.0.10 | PostgreSQL provider |
| Swashbuckle | 6.8.1 | OpenAPI/Swagger |
| HealthChecks | 8.0.2 | Health monitoring |

## Notes
- No concrete entities defined yet (add as needed)
- Features folder empty (add CQRS features here)
- Repositories folder empty (add repositories as needed)
- Migrations folder empty (create after adding entities)
- Message broker folder empty (add Kafka integration later)
- Caching service placeholder (integrate Redis later)

## Architecture Compliance
✅ **Domain Layer**: No external dependencies
✅ **Application Layer**: Depends only on Domain
✅ **Infrastructure Layer**: Depends on Application and Domain
✅ **API Layer**: Depends on Infrastructure, Application, and Domain

## Project Status
- **Phase 1**: ✅ Complete - Project structure generated
- **Phase 2**: ⏳ Pending - Add entities and features
- **Phase 3**: ⏳ Pending - Add tests
- **Phase 4**: ⏳ Pending - Advanced features

---

**Generated**: 2025-10-23
**Version**: 1.0
**Architecture**: Clean Architecture + CQRS
**Framework**: .NET 8
**Database**: PostgreSQL
