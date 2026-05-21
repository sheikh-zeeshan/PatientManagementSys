# Patient Management API — Claude Harness

## Project Overview
A .NET 8 Web API built with **Clean Architecture** for managing and searching patient records.
Database: **SQLite** (auto-created on first run via `EnsureCreated`).

---

## Architecture

```
PatientManagementSys/
├── src/
│   ├── PatientManagement.Domain/          # Entities + repository interfaces (no dependencies)
│   ├── PatientManagement.Application/     # CQRS handlers (MediatR), DTOs, DI registration
│   ├── PatientManagement.Infrastructure/  # EF Core + SQLite, repository impl, seeder
│   └── PatientManagement.API/             # Minimal API endpoints, Program.cs
└── CLAUDE.md
```

### Dependency Direction
```
API → Infrastructure → Application → Domain
```

---

## Build & Run

```bash
# Build entire solution
dotnet build

# Run the API (starts on https://localhost:5001 / http://localhost:5000)
dotnet run --project src/PatientManagement.API

# Swagger UI (development)
https://localhost:5001/swagger
```

---

## Search Endpoint

```
GET /api/patients/search
```

| Query Param   | Type       | Match       | Example                |
|---------------|------------|-------------|------------------------|
| `name`        | string     | Partial     | `?name=john`           |
| `dateOfBirth` | datetime   | Exact date  | `?dateOfBirth=1985-03-15` |
| `mrn`         | string     | Exact       | `?mrn=MRN-001`         |
| `phone`       | string     | Partial     | `?phone=555-01`        |

At least one parameter is required. Parameters can be combined.

---

## Key Files

| Layer          | File                                                                 | Purpose                        |
|----------------|----------------------------------------------------------------------|--------------------------------|
| Domain         | `src/PatientManagement.Domain/Entities/Patient.cs`                   | Patient entity                 |
| Domain         | `src/PatientManagement.Domain/Repositories/IPatientRepository.cs`    | Search interface               |
| Application    | `src/PatientManagement.Application/Features/Patients/Queries/`       | MediatR query + handler        |
| Application    | `src/PatientManagement.Application/DTOs/PatientDto.cs`               | API response shape             |
| Infrastructure | `src/PatientManagement.Infrastructure/Persistence/AppDbContext.cs`   | EF Core DbContext              |
| Infrastructure | `src/PatientManagement.Infrastructure/Persistence/Repositories/`     | SQLite search implementation   |
| Infrastructure | `src/PatientManagement.Infrastructure/Persistence/Seeders/`          | 12 sample patients on startup  |
| API            | `src/PatientManagement.API/Endpoints/PatientEndpoints.cs`            | Minimal API endpoint mapping   |
| API            | `src/PatientManagement.API/Program.cs`                               | Startup & DI composition root  |

---

## Database

- **Provider**: SQLite via `Microsoft.EntityFrameworkCore.Sqlite`
- **File**: `patients.db` (created next to the running binary)
- **Connection string**: `appsettings.json` → `ConnectionStrings:DefaultConnection`
- **Schema**: Managed by `EnsureCreated()` in `DbSeeder.SeedAsync()`

---

## Packages

| Project        | Package                               | Version  |
|----------------|---------------------------------------|----------|
| Application    | MediatR                               | 14.x     |
| Infrastructure | Microsoft.EntityFrameworkCore.Sqlite  | 8.0.0    |
| Infrastructure | Microsoft.EntityFrameworkCore.Tools   | 10.x     |
| API            | Microsoft.EntityFrameworkCore.Design  | 8.0.0    |
| API            | Swashbuckle.AspNetCore                | 6.x      |
