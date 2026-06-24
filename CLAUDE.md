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

---

## Coding Conventions & Rules

### Naming
| Thing | Convention | Example |
|---|---|---|
| Entity class | PascalCase noun | `Patient`, `Appointment` |
| Interface | `I` prefix + PascalCase | `IPatientRepository` |
| DTO | `record`, suffix `Dto` | `PatientDto` |
| Query (read) | suffix `Query` | `SearchPatientsQuery` |
| Command (write) | suffix `Command` | `CreatePatientCommand` |
| Handler | matches request + `Handler` | `SearchPatientsHandler` |
| Endpoint class | suffix `Endpoints`, static | `PatientEndpoints` |
| DI extension | `DependencyInjection.cs` per layer | one file per project |
| EF config | suffix `Configuration` | `PatientConfiguration` |

### File layout
- **One class per file.** File name must match class name exactly.
- Folders mirror namespace segments: `Features/Patients/Queries/SearchPatientsQuery.cs`
- Each layer's DI registrations belong **only** in that layer's `DependencyInjection.cs`.

### Must always do
- Use `record` for all DTOs (immutable, value equality).
- Use `async/await` end-to-end — no `.Result` or `.Wait()`.
- Pass `CancellationToken` through every async call chain.
- Implement `IEntityTypeConfiguration<T>` for every EF entity (no inline `OnModelCreating` configuration).
- Return `IEnumerable<T>` or `IReadOnlyList<T>` from repository methods — never expose `IQueryable` outside Infrastructure.
- Validate at the endpoint level before sending to MediatR (return `Results.BadRequest` early).

### Must never do
- ❌ Put business/query logic inside endpoint lambdas — that belongs in the handler.
- ❌ Reference `Infrastructure` from `Application` or `Domain`.
- ❌ Reference `API` from any other layer.
- ❌ Use `context.Patients.ToList()` without `async` — always `ToListAsync`.
- ❌ Expose `AppDbContext` outside of `Infrastructure`.
- ❌ Add NuGet packages to `Domain` — it must have zero dependencies.

---

## How to Add a New Feature

Follow these steps **in order** every time you add a new endpoint or entity.

### Example: add "Get patient by ID"

**Step 1 — Domain** (if new data is needed)
```
src/PatientManagement.Domain/Repositories/IPatientRepository.cs
```
Add the new method signature to the interface:
```csharp
Task<Patient?> GetByIdAsync(int id, CancellationToken ct = default);
```

**Step 2 — Application: DTO** (if response shape differs)
```
src/PatientManagement.Application/DTOs/PatientDto.cs   ← reuse if same shape
```

**Step 3 — Application: Query + Handler**
Create two files under `Features/<Entity>/Queries/` (reads) or `Commands/` (writes):
```
src/PatientManagement.Application/Features/Patients/Queries/GetPatientByIdQuery.cs
src/PatientManagement.Application/Features/Patients/Queries/GetPatientByIdHandler.cs
```
```csharp
// Query
public record GetPatientByIdQuery(int Id) : IRequest<PatientDto?>;

// Handler — inject IPatientRepository, call it, map to DTO
```

**Step 4 — Infrastructure: implement the repository method**
```
src/PatientManagement.Infrastructure/Persistence/Repositories/PatientRepository.cs
```
Add the new method — EF Core query only, no business logic.

**Step 5 — API: map the endpoint**
```
src/PatientManagement.API/Endpoints/PatientEndpoints.cs
```
Add inside `MapPatientEndpoints`:
```csharp
group.MapGet("/{id:int}", async (int id, ISender mediator, CancellationToken ct) =>
{
    var result = await mediator.Send(new GetPatientByIdQuery(id), ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.WithName("GetPatientById")
.WithOpenApi();
```

**Step 6 — Build & smoke test**
```bash
dotnet build
dotnet run --project src/PatientManagement.API
# Open https://localhost:5001/swagger and test the new endpoint
```

> **Checklist before committing**
> - [ ] Interface updated in Domain
> - [ ] Handler registered via `AddMediatR` (automatic — assembly scan)
> - [ ] Repository method implemented
> - [ ] Endpoint mapped and named
> - [ ] `dotnet build` — 0 errors, 0 warnings

---

## Git Workflow & Commit Format

### Branch naming
```
feature/<short-description>     # new functionality
fix/<short-description>         # bug fix
chore/<short-description>       # tooling, config, deps
refactor/<short-description>    # code restructure, no behaviour change
docs/<short-description>        # docs / CLAUDE.md updates only
```
Examples: `feature/get-patient-by-id`, `fix/search-case-sensitivity`, `chore/upgrade-efcore`

### Conventional commit messages
```
<type>(<scope>): <short summary>

[optional body]

Co-Authored-By: Claude Sonnet 4.6 <noreply@anthropic.com>
```

| Type | When to use |
|---|---|
| `feat` | new endpoint, new entity, new query/command |
| `fix` | bug correction |
| `refactor` | restructure without behaviour change |
| `chore` | package updates, build changes |
| `test` | adding or updating tests |
| `docs` | CLAUDE.md, README, comments only |

Example:
```
feat(patients): add get-by-id endpoint

Adds GET /api/patients/{id} returning 404 when not found.
Implements GetPatientByIdQuery + handler + repository method.
```

### PR checklist
Before opening a PR ensure:
- [ ] `dotnet build` passes with 0 warnings
- [ ] Every new public method has a clear name (no abbreviations)
- [ ] No `obj/` or `bin/` files staged (`.gitignore` covers these)
- [ ] `patients.db` is **not** committed (runtime artifact)
- [ ] New endpoint is visible in Swagger UI
- [ ] PR description uses the template (Summary + Test plan sections)

---

## Testing Strategy

Tests are **not yet in the solution** — add them when the first test is written.

### Recommended project layout
```
tests/
├── PatientManagement.Domain.Tests/         # (future) domain model unit tests
├── PatientManagement.Application.Tests/    # handler unit tests (xUnit + Moq)
└── PatientManagement.API.Tests/            # integration tests (WebApplicationFactory)
```

Add test projects with:
```bash
dotnet new xunit -n PatientManagement.Application.Tests -o tests/PatientManagement.Application.Tests
dotnet sln add tests/PatientManagement.Application.Tests
dotnet add tests/PatientManagement.Application.Tests package Moq
dotnet add tests/PatientManagement.Application.Tests reference src/PatientManagement.Application
```

### What to test per layer

**Application (unit tests — mock the repository)**
```csharp
// Arrange
var repoMock = new Mock<IPatientRepository>();
repoMock.Setup(r => r.SearchAsync("john", null, null, null, default))
        .ReturnsAsync(new[] { new Patient { FirstName = "John", ... } });

var handler = new SearchPatientsHandler(repoMock.Object);

// Act
var result = await handler.Handle(new SearchPatientsQuery("john", null, null, null), default);

// Assert
Assert.Single(result);
Assert.Equal("John", result.First().FirstName);
```

**API (integration tests — real SQLite in-memory)**
```csharp
var factory = new WebApplicationFactory<Program>()
    .WithWebHostBuilder(b => b.ConfigureServices(services =>
    {
        // replace SQLite file DB with in-memory for tests
        services.RemoveDbContext<AppDbContext>();
        services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("TestDb"));
    }));

var client = factory.CreateClient();
var response = await client.GetAsync("/api/patients/search?name=john");
response.EnsureSuccessStatusCode();
```

### Run tests
```bash
dotnet test                                    # all tests
dotnet test --filter "FullyQualifiedName~Search"  # filter by name
dotnet test --logger "console;verbosity=detailed"
```

---

## CI / CD — GitHub Actions

File: `.github/workflows/ci.yml`

The pipeline runs automatically on:
- Every `push` to `feature/**`, `fix/**`, `refactor/**` branches
- Every **pull request** targeting `main`

### Pipeline steps
```
1. Checkout code
2. Setup .NET 8
3. dotnet restore
4. dotnet build --configuration Release --warnaserror   ← warnings = errors
5. dotnet test  --configuration Release                  ← runs all xUnit tests
6. Upload test results (.trx) as artifact
7. Upload coverage report (Cobertura XML) as artifact
```

### What blocks a merge
The `main` branch is **protected**. A PR cannot be merged unless:
1. ✅ CI job `Build & Test (.NET 8)` passes (all tests green, 0 warnings)
2. ✅ At least **1 CODEOWNER approval** (see Roles section below)

If CI fails the merge button on GitHub is **greyed out** — there is no bypass.

---

## Roles & Review Process

File: `.github/CODEOWNERS`

### Role definitions

| Role | Responsibility | GitHub action |
|---|---|---|
| **Developer** | Writes code, creates the PR, pushes to `feature/*` | Opens PR, responds to review comments |
| **CodeReviewer** | Reviews logic quality, tests, naming, patterns | Approves or requests changes on Application + Infrastructure |
| **TeamLead** | Signs off on architecture, domain rules, CI/CD, CLAUDE.md | Final approval on all layers; approval unblocks the merge |

### Who reviews what (CODEOWNERS mapping)

| Code path | Required reviewer role |
|---|---|
| `src/PatientManagement.Domain/` | **TeamLead** — core contract changes |
| `src/PatientManagement.Application/` | **TeamLead + CodeReviewer** |
| `src/PatientManagement.Infrastructure/` | **CodeReviewer** |
| `src/PatientManagement.API/` | **TeamLead** |
| `tests/` | **CodeReviewer** — validates test quality |
| `.github/`, `CLAUDE.md` | **TeamLead** only |

### Adding real team members
When you add collaborators to the repo, update `.github/CODEOWNERS`:
```
# Replace placeholders with real GitHub usernames:
src/PatientManagement.Domain/      @your-teamlead-username
src/PatientManagement.Application/ @your-teamlead-username @your-reviewer-username
src/PatientManagement.Infrastructure/ @your-reviewer-username
tests/                             @your-reviewer-username
.github/                           @your-teamlead-username
```

### PR lifecycle (end-to-end)
```
Developer                    GitHub Actions             TeamLead / CodeReviewer
─────────────────────────────────────────────────────────────────────────────
1. git push feature/xyz
2. gh pr create              ← CI triggers automatically
                             3. dotnet build + test
                             4. ✅ green / ❌ red posted on PR
                                                      5. CODEOWNERS auto-assigned
                                                      6. Review + approve / request changes
7. Address review comments
   (new push re-triggers CI)
                             8. CI re-runs
                             9. ✅ green
                                                      10. Final approval
11. Merge PR to main ✅
```
