# AuthService Microservice

## Description
AuthService microservice following Clean Architecture + CQRS patterns. This service is designed to handle authentication and authorization operations with a scalable, maintainable architecture.

## Technology Stack
- .NET 8
- PostgreSQL
- MediatR (CQRS)
- FluentValidation
- AutoMapper
- Entity Framework Core

## Project Structure

```
src/
├── AuthService.Domain/          # Core business entities and logic
│   └── Common/                  # Base entities and interfaces
├── AuthService.Application/     # CQRS commands/queries, DTOs, business logic
│   ├── Features/               # Vertical slices (empty, ready for features)
│   └── Common/
│       ├── Interfaces/         # Application interfaces
│       ├── Behaviors/          # MediatR pipeline behaviors
│       ├── Exceptions/         # Custom exceptions
│       └── Models/             # Common models (Result, PaginatedList)
├── AuthService.Infrastructure/  # Data access, external services
│   ├── Persistence/            # Database context and configurations
│   ├── Services/               # Service implementations
│   └── Caching/                # Caching infrastructure (Redis-ready)
└── AuthService.Api/            # REST API controllers, middleware
    ├── Controllers/            # API controllers
    ├── Middleware/             # Custom middleware
    └── Filters/                # Action filters
```

## Architecture Highlights

### Clean Architecture
- **Domain Layer**: Contains core business entities with no external dependencies
- **Application Layer**: Implements use cases using CQRS pattern via MediatR
- **Infrastructure Layer**: Handles data persistence, external service integrations
- **API Layer**: Exposes RESTful endpoints, handles HTTP concerns

### CQRS with MediatR
- Commands and queries separated for better scalability
- Pipeline behaviors for cross-cutting concerns:
  - **LoggingBehavior**: Logs all requests
  - **ValidationBehavior**: Automatic validation using FluentValidation
  - **PerformanceBehavior**: Monitors long-running requests
  - **TransactionBehavior**: Wraps commands in database transactions

### Entity Features
- **Audit Fields**: All entities track creation and modification metadata
- **Soft Delete**: Entities are marked as deleted rather than physically removed
- **Global Query Filters**: Soft-deleted entities automatically excluded from queries

## Setup

### Prerequisites
- .NET 8 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- PostgreSQL 16+ ([Download](https://www.postgresql.org/download/))
- Docker (optional, for containerized database)

### Database Setup

#### Using Docker (Recommended)
```bash
docker run -d \
  --name authservice-db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=AuthServiceDb \
  -p 5432:5432 \
  postgres:16
```

#### Manual PostgreSQL Setup
1. Install PostgreSQL 16+
2. Create a database named `AuthServiceDb`
3. Update connection string in `appsettings.json` if needed

### Running the Application

#### 1. Restore Dependencies
```bash
cd src
dotnet restore
```

#### 2. Build the Solution
```bash
dotnet build
```

#### 3. Run the API
```bash
cd src/AuthService.Api
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5081
- HTTPS: https://localhost:5082

### API Documentation
Once running, access Swagger UI at:
- **Swagger UI**: http://localhost:5081/swagger

### Health Check
Verify the service is running:
```bash
curl http://localhost:5081/health
```

Expected response:
```json
{
  "status": "Healthy",
  "timestamp": "2025-10-23T...",
  "service": "AuthService"
}
```

## Development

### Database Migrations (PostgreSQL)

#### Create Migration
```bash
cd src/AuthService.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../AuthService.Api
```

#### Apply Migration
```bash
dotnet ef database update --startup-project ../AuthService.Api
```

#### Remove Last Migration
```bash
dotnet ef migrations remove --startup-project ../AuthService.Api
```

### Run Tests
```bash
dotnet test
```

### Code Quality
The project is configured with:
- Nullable reference types enabled
- XML documentation comments
- File-scoped namespaces
- Modern C# conventions

## Configuration

### Connection String
Update `appsettings.json` or `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=AuthServiceDb;Username=postgres;Password=postgres"
  }
}
```

### API Settings
```json
{
  "ApiSettings": {
    "ApiVersion": "1.0",
    "ApiTitle": "AuthService API"
  }
}
```

## API Versioning
The API uses URL-based versioning. All endpoints are versioned:
```
GET /api/v1/health
```

## CORS
CORS is configured to allow all origins in development. Update the CORS policy in `Program.cs` for production:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## Middleware Pipeline
1. **ExceptionHandlingMiddleware**: Global exception handler
2. **RequestLoggingMiddleware**: Logs all HTTP requests
3. **Swagger**: Development only
4. **CORS**: Cross-origin resource sharing
5. **Authentication/Authorization**: Ready for JWT integration
6. **Controllers**: API endpoints
7. **Health Checks**: `/health` endpoint

## Features to Be Added
- [ ] Entity models
- [ ] CQRS features (commands/queries)
- [ ] JWT authentication
- [ ] Role-based authorization
- [ ] Redis caching
- [ ] Kafka integration
- [ ] Unit tests
- [ ] Integration tests

## Architecture Decisions
- **Clean Architecture**: Ensures separation of concerns and testability
- **CQRS Pattern**: Separates read and write operations for scalability
- **Repository Pattern**: Abstracts data access (to be implemented)
- **Soft Delete**: Preserves data for audit and recovery
- **Audit Fields**: Tracks who created/modified entities and when
- **Global Query Filters**: Automatically excludes soft-deleted records

## Contributing
This is a template microservice. Extend by:
1. Adding entities to the Domain layer
2. Creating CQRS features in the Application layer
3. Implementing repositories in the Infrastructure layer
4. Adding controllers in the API layer

## License
This project is provided as a template for building microservices.

## Support
For issues or questions, please refer to the project documentation or create an issue in the repository.

---

**Generated with Clean Architecture + CQRS Template**
Version: 1.0
Date: 2025-10-23
