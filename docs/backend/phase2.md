# InfraPulse | Phase 2: Backend Engineering and Deployment Foundation

> **Document type:** Architecture, implementation record, developer onboarding and verification guide  
> **Project:** InfraPulse  
> **Scope:** Phase 2, ASP.NET Core backend, PostgreSQL persistence, OpenAPI/Swagger, Docker packaging and Git workflow  
> **Status:** Tasks 1–8 implemented and reported verified; Task 9 documentation prepared, GitHub publication to be confirmed  
> **Evidence basis:** Commands, source excerpts and test results supplied during development. Some final repository files were not independently inspected; where appropriate, this guide says **verify** rather than claiming unobserved behavior.

## Executive summary

InfraPulse is an infrastructure automation and application deployment platform intended to allow users to **register, deploy, monitor and manage applications** through a web dashboard, CLI and API. Phase 2 establishes the backend foundation for that product: a C# ASP.NET Core HTTP API, a model for registered applications, five CRUD operations, PostgreSQL persistence through Entity Framework Core, interactive API documentation, and a reproducible Docker Compose development deployment.

The significance is architectural rather than merely procedural. InfraPulse now has a working **application registry** that can serve as a future control-plane component. A React dashboard or CLI can call the same API, while future worker and infrastructure integrations can consume persisted application metadata. The platform does **not yet** deploy applications, provision infrastructure, authenticate users, or provide full monitoring merely because this foundation exists. Those capabilities are subsequent work.

### Business and engineering value

- **Single interface for application records:** Consistent REST routes for registering, reading, changing and removing managed application definitions.
- **Durability:** Application records survive API process restarts because they are stored in PostgreSQL rather than a process-local list.
- **Repeatability:** A multi-stage Docker build and Compose configuration provide a reproducible development runtime with fewer machine-specific dependencies.
- **Discoverability:** OpenAPI describes available operations and Swagger UI gives developers an interactive way to explore them.
- **Evolution path:** Solution structure, database migrations and feature-branch commits provide a basis for incremental delivery and future automation.

### Verified evidence at a glance

| Evidence | Observed result | Meaning |
| --- | --- | --- |
| `dotnet --list-sdks` | `10.0.405` | .NET 10 SDK available in the Ubuntu terminal |
| `dotnet build InfraPulse.Api.csproj` | `Build succeeded` | Backend compiles |
| `GET /api/health` | HTTP `200 OK`, JSON `"Healthy"` | HTTP server responds |
| EF migration update | `No migrations were applied. The database is already up to date.` | EF Core reached the configured database and found no pending migrations |
| PostgreSQL `\dt` | `Applications`, `__EFMigrationsHistory` | Schema tables exist |
| PostgreSQL TCP authentication | `current_user = infrapulse`, `current_database = infrapulse` | Password authentication succeeded in the tested container TCP connection |
| `GET /api/applications` after API restart | HTTP `200 OK`, previously registered `InfraPulseTestApp` returned | Persistence across an API restart reported and demonstrated |
| `GET /openapi/v1.json` | HTTP `200 OK`, OpenAPI `3.1.1` | OpenAPI document available |
| Swagger UI | User reported successful operation | Interactive API interface works; full individual CRUD test log not supplied |
| `docker compose ps` | `infrapulse-api` running; `infrapulse-postgres` healthy | Both services started under Docker Compose |
| Containerized API tests | User reported containerization worked | Containerized behavior reported successful; detailed final curl transcript not supplied |

---

## 1. Architecture and system boundaries

### 1.1 Where Phase 2 fits

The intended InfraPulse repository contains these major components:

| Area | Technology / responsibility | Phase 2 relationship |
| --- | --- | --- |
| `frontend/` | React and JavaScript dashboard | Future client of the REST API |
| `backend/` | ASP.NET Core / C# | **Primary Phase 2 deliverable** |
| `worker/` | Python automation | Future execution layer for deployments and infrastructure tasks |
| `cli/` | Command-line interface | Future client of the same API |
| `infrastructure/` | Terraform and Ansible | Future provisioning and configuration integration |
| `monitoring/` | Prometheus and Grafana | Future observability stack |
| `database/` | Database-related project area | PostgreSQL is currently configured in Compose; no additional scripts are assumed |
| `docs/` | Project architecture and implementation guides | Maintains design and operational knowledge |

### 1.2 Request and data flow

1. A caller sends an HTTP request to the ASP.NET Core API.
2. An application-management route validates the input and delegates persistence through `InfraPulseDbContext`.
3. Entity Framework Core translates model operations into SQL using the Npgsql PostgreSQL provider.
4. PostgreSQL stores the record in the `Applications` table.
5. The API returns a JSON response and appropriate HTTP status.
6. When the API restarts, it can query the same persisted records again.

In the Compose network, the API reaches PostgreSQL using the service hostname **`postgres`** on port **5432**. The API listens inside its container on **8080**, mapped to **127.0.0.1:5000** on the Ubuntu host. The database port is also bound to host loopback, not to all host interfaces.

### 1.3 Explicit boundaries

The Phase 2 CRUD API manages **application metadata**, not actual deployments. `Status = "Pending"` is a default model value, not evidence of a deployment state machine. The current endpoint design does not establish authentication, authorization, rate limits, audit logging, background job dispatch, or production-grade health dependencies. Swagger UI is configured for development, not intended as a public production administration interface.

---

## 2. Phase 2 delivery register

| # | Task | Outcome | State |
| --- | --- | --- | --- |
| 1 | Verify .NET SDK installation | .NET 10 SDK available and API builds | Complete |
| 2 | Create C# solution | Solution created for organizing .NET projects | Complete, user confirmed |
| 3 | Create Web API project | ASP.NET Core API with health endpoint | Complete |
| 4 | Create application models | `Application` model created | Complete |
| 5 | Implement application management endpoints | Five CRUD routes implemented and tested | Complete, user confirmed |
| 6 | Connect PostgreSQL | EF Core persistence, migration, restart persistence | Complete |
| 7 | Test API using Swagger | OpenAPI JSON and Swagger UI working | Complete, user reported |
| 8 | Containerise API | API image and Compose service running with PostgreSQL | Complete, user reported |
| 9 | Document and push to GitHub | This document prepared; final documentation commit/push pending confirmation | In progress |

---

## Task 1. Verify .NET SDK installation

### Objective and rationale

The .NET **SDK** is the toolchain used to create, restore, compile, test and publish the C# backend. A runtime alone can execute a compiled application but does not supply the full development toolchain. Establishing a working SDK first prevents confusing application-code failures with missing or incompatible tooling.

### What was implemented

.NET was installed on the Ubuntu server and the selected terminal SDK was verified:

```bash
which dotnet
dotnet --list-sdks
dotnet --info
```

Observed active executable:

```text
/home/micheal/.local/share/dotnetup/dotnet/dotnet
```

Observed SDK:

```text
10.0.405 [/home/micheal/.local/share/dotnetup/dotnet/sdk]
```

The backend targets `net10.0` and has been built successfully using `dotnet build` with an explicit project path.

### Why this matters to InfraPulse

- Ensures the API can be built reproducibly on the development server.
- Enables `dotnet new`, package restoration, EF tooling and publishing.
- Establishes the .NET major version that should be reflected in Docker build/runtime images.

### Tooling caveat

VS Code C# Doctor previously detected an older `10.0.116` SDK under `/usr/lib/dotnet`, while the Bash terminal detected `10.0.405`. This was traced to different `PATH` environments in the Remote SSH extension host. The final C# Doctor status was not confirmed. This is an **editor tooling issue**, distinct from the verified command-line build.

### Verification / acceptance

```bash
dotnet --list-sdks
cd ~/projects/InfraPulse/backend
dotnet build InfraPulse.Api.csproj
```

**Acceptance:** A compatible .NET 10 SDK is selected and the project builds.

---

## Task 2. Create the C# solution

### Objective and rationale

A .NET solution groups one or more related projects into a coherent development unit. It makes it easier to build the API and, in future, include unit tests, integration tests, shared libraries or other .NET components. The solution is an **organizational and build artifact**, not a running service.

### What was implemented

The user confirmed creation of a solution named `InfraPulse.slnx`, associated with the existing API project `InfraPulse.Api.csproj`.

Typical creation commands:

```bash
cd ~/projects/InfraPulse/backend
dotnet new sln -n InfraPulse
dotnet sln InfraPulse.slnx add InfraPulse.Api.csproj
```

**Note:** These are reproducibility commands. Do not rerun `dotnet new sln` if the solution already exists.

### Responsibilities of the files

- `InfraPulse.slnx`: Declares the solution and project membership.
- `InfraPulse.Api.csproj`: Declares the actual API project, target framework and package references.

### Verification

```bash
dotnet sln InfraPulse.slnx list
dotnet build InfraPulse.slnx
```

Expected membership includes `InfraPulse.Api.csproj`. The user confirmed the solution task complete; the full membership output was not included in the shared evidence.

### Architectural value

As InfraPulse expands, the solution can include dedicated automated test projects without mixing their code into the web API itself.

---

## Task 3. Create the ASP.NET Core Web API project

### Objective and rationale

The Web API provides the **control-plane HTTP interface** for InfraPulse. A dashboard and CLI should not each implement their own database logic; both can communicate with a consistent backend API. This centralizes validation, persistence and eventually authorization and deployment orchestration.

### What was implemented

An ASP.NET Core 10 API was created in `backend/`. Key files include:

| File | Responsibility |
| --- | --- |
| `InfraPulse.Api.csproj` | Build target and NuGet dependencies |
| `Program.cs` | Application entry point, dependency injection, middleware and minimal API routes |
| `appsettings.json` | Non-secret configuration defaults |
| `Properties/launchSettings.json` | Development launch profiles |
| `InfraPulse.Api.http` | Optional HTTP request examples for manual testing |

The health endpoint was added:

```csharp
app.MapGet("/api/health", () => Results.Ok("Healthy"));
```

The API is hosted by Kestrel. During development, it was run on host loopback port 5000:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://127.0.0.1:5000
```

### Why the health endpoint exists

It offers a lightweight check that the HTTP process is alive and routing requests. This is useful for manual smoke tests and future orchestration probes. **It is not yet a full readiness check:** it does not query PostgreSQL or the Python worker.

### Verification

```bash
curl -i http://127.0.0.1:5000/api/health
```

Observed HTTP `200 OK` and JSON string `"Healthy"`.

### Operational considerations

- `ASPNETCORE_ENVIRONMENT=Development` enables development-specific behavior such as mapped OpenAPI and Swagger UI in the current configuration.
- `Production` is not a synonym for running on Ubuntu; it is an application environment setting.
- HTTPS redirection previously warned that no HTTPS port was configured when running HTTP locally. Production HTTPS termination remains a separate deployment design decision.
- If port 5000 is occupied, inspect the existing listener before launching another API instance.

---

## Task 4. Create the application model

### Objective and rationale

The application model defines the core record that InfraPulse manages. It provides a consistent shape for incoming/outgoing API data and for database persistence. It is the beginning of a domain model for registered applications, not a full deployment specification.

### Implemented model

`backend/Models/Application.cs`:

```csharp
namespace InfraPulse.Api.Models;

public class Application
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### Field-by-field explanation

| Field | Type | Purpose | Current behavior |
| --- | --- | --- | --- |
| `Id` | `Guid` | Unique stable identity for the application | Generated for new records |
| `Name` | `string` | Human-readable application identifier | Required by POST/PUT handler validation |
| `RepositoryUrl` | `string` | Source repository reference | Required as non-empty text; URL format validation not yet shown |
| `Status` | `string` | Placeholder for application lifecycle status | Initialized to `Pending` |
| `CreatedAt` | `DateTime` | Registration timestamp | Set to UTC on creation |

### Why this matters to the platform

These fields give future deployment workers enough initial context to identify **which registered application** a job refers to and where its source code is located. They do not yet describe build instructions, target environment, credentials, deployment strategy or infrastructure resources. Those require future domain models and validation.

### Verification

```bash
cat Models/Application.cs
dotnet build InfraPulse.Api.csproj
```

### Design considerations for future iterations

- Use request DTOs instead of binding the persistence entity directly for create/update.
- Validate repository URLs and allowable statuses.
- Introduce explicit application ownership, lifecycle timestamps and audit metadata.
- Avoid implying `Pending` means a real deployment job has been queued.

---

## Task 5. Implement application management endpoints

### Objective and rationale

InfraPulse requires an API that clients can use to register and maintain application metadata. The five CRUD endpoints form the application registry. They are a prerequisite for future deployment and monitoring workflows, because those workflows need a persistent application identity.

### Implemented contract

| HTTP method | Route | Intent | Expected success status |
| --- | --- | --- | --- |
| `POST` | `/api/applications` | Register an application | `201 Created` |
| `GET` | `/api/applications` | List registered applications | `200 OK` |
| `GET` | `/api/applications/{id}` | Fetch a specific application | `200 OK` |
| `PUT` | `/api/applications/{id}` | Update name and repository URL | `200 OK` |
| `DELETE` | `/api/applications/{id}` | Remove a registered application | `204 No Content` |

### Implemented behavior

- New records receive a server-generated GUID, `Pending` status and UTC creation time.
- POST and PUT reject blank names or repository URLs with `400 Bad Request`.
- GET-by-ID, PUT and DELETE return `404 Not Found` when the requested record does not exist.
- POST returns a resource location pointing to `/api/applications/{id}`.
- After Task 6, handlers use asynchronous EF Core operations and `SaveChangesAsync()` rather than a process-local `List<Application>`.

### Example request

```bash
curl -i -X POST http://127.0.0.1:5000/api/applications \
  -H 'Content-Type: application/json' \
  -d '{"name":"ExampleApp","repositoryUrl":"https://github.com/example/example-app"}'
```

A successful POST should return `201 Created` and a JSON representation with `id`, `name`, `repositoryUrl`, `status`, and `createdAt`.

### Why this matters to different users

- **Dashboard developer:** Can build a list/detail/edit experience against stable routes.
- **CLI developer:** Can automate application registration without direct database access.
- **Platform engineer:** Can build later deployment commands against a registered application ID.
- **Technical lead:** Can test HTTP semantics and evolve the API contract independently of the UI.

### Current limitations

- No authentication or per-user authorization has been demonstrated.
- The model is bound directly in POST/PUT; dedicated input DTOs would improve contract safety.
- `RepositoryUrl` is checked for non-empty text, not for a valid or allowed URL.
- A successful registration does not clone a repository or deploy software.
- Concurrent update conflicts and pagination are not yet implemented.

### Verification

Test success and failure paths for each operation. In particular, verify `400`, `404`, `201`, `200` and `204` as applicable. The user reported the management endpoints implemented and confirmed working.

---

## Task 6. Connect PostgreSQL and persist application records

### Objective and rationale

The initial API used an in-memory list. That was useful for quickly validating the HTTP contract but lost all records when the API restarted. PostgreSQL makes the application registry durable and separates application process lifecycle from data lifecycle.

### Components and responsibilities

| Component | Purpose |
| --- | --- |
| PostgreSQL 17 container | Relational database engine |
| Docker named volume `postgres_data` | Preserves database files across normal container replacement/restarts |
| `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 | EF Core provider translating operations to PostgreSQL |
| `Microsoft.EntityFrameworkCore.Design` 10.0.0 | Design-time support for migrations |
| `InfraPulseDbContext` | EF Core unit of work and `Applications` mapping |
| EF Core migration files | Version-controlled schema evolution |
| ASP.NET Core configuration | Supplies connection settings to the API |

### Database context

`backend/Data/InfraPulseDbContext.cs` follows this design:

```csharp
using Microsoft.EntityFrameworkCore;
using InfraPulse.Api.Models;

namespace InfraPulse.Api.Data;

public class InfraPulseDbContext : DbContext
{
    public InfraPulseDbContext(DbContextOptions<InfraPulseDbContext> options)
        : base(options) { }

    public DbSet<InfraPulse.Api.Models.Application> Applications
        => Set<InfraPulse.Api.Models.Application>();
}
```

`Program.cs` registers the context using dependency injection:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is not configured.");

builder.Services.AddDbContext<InfraPulseDbContext>(options =>
    options.UseNpgsql(connectionString));
```

This gives each HTTP request access to a scoped context and removes the need for route handlers to manually open SQL connections.

### Migrations and schema

An initial EF Core migration was generated and applied to the development database. The observed tables are:

```text
public."Applications"
public."__EFMigrationsHistory"
```

`__EFMigrationsHistory` tracks migrations already applied so EF Core does not reapply them on every update.

Typical commands:

```bash
cd ~/projects/InfraPulse/backend
dotnet ef migrations list --project InfraPulse.Api.csproj
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project InfraPulse.Api.csproj
```

The observed update reported:

```text
No migrations were applied. The database is already up to date.
Done.
```

This means no migration remained pending at that point; it does not mean the migration command always creates tables on every run.

### Authentication and configuration

For local host execution, the API connects to `127.0.0.1:5432`. Inside Docker Compose, it connects to `postgres:5432` using the service name.

The development setup uses a root `.env` for `POSTGRES_PASSWORD` and ASP.NET Core User Secrets when running the API directly on Ubuntu. **Do not commit** either real password values or a connection string containing credentials.

A `28P01` PostgreSQL password-authentication error was encountered during setup and resolved before successful EF migration verification. Changing the Compose `.env` password does not automatically change an existing PostgreSQL user's password in a persisted database volume.

### Persistence evidence

A record named `InfraPulseTestApp` was registered and retrieved after the API restarted. The observed API response was HTTP `200 OK` and included a stable GUID, `Pending` status and UTC creation time. The demonstrated behavior establishes persistence across an **API restart**. Durability across volume deletion was neither tested nor expected.

### Data durability caveat

A named volume protects data from normal container restarts/recreation but is **not a backup strategy**. `docker compose down -v` removes named volumes and can destroy database data. Production needs backups, restore testing, access controls and a retention policy.

### Verification

```bash
cd ~/projects/InfraPulse
docker compose ps
docker compose exec postgres psql -U infrapulse -d infrapulse -c '\dt'
```

For API-level proof, register an application, restart only the API, then retrieve it again.

---

## Task 7. Expose OpenAPI and test with Swagger UI

### Objective and rationale

An API is easier to adopt when its operations are discoverable and testable without reverse-engineering source code. OpenAPI provides a machine-readable description; Swagger UI provides an interactive browser interface over that description.

### Implemented configuration

The ASP.NET Core project includes `Microsoft.AspNetCore.OpenApi` and uses:

```csharp
builder.Services.AddOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "InfraPulse API v1");
    });
}
```

Swagger UI was added after the OpenAPI document was confirmed working. The final package version should be verified from `InfraPulse.Api.csproj`.

### Verified OpenAPI output

```bash
curl -i http://127.0.0.1:5000/openapi/v1.json
```

Observed HTTP `200 OK`, OpenAPI `3.1.1`, and paths for:

- `GET /api/health`
- `GET /api/applications`
- `POST /api/applications`
- `GET /api/applications/{id}`
- `PUT /api/applications/{id}`
- `DELETE /api/applications/{id}`

The generated schema also described the `Application` fields. A leftover weather forecast sample route was present in the observed document; it should be removed when no longer needed.

### How a new developer tests it

1. Start the API in `Development` mode, or start the development Compose stack.
2. If working through Remote SSH, forward host port `5000` in VS Code.
3. Open `http://localhost:5000/swagger` in the browser.
4. Expand an endpoint and select **Try it out**.
5. Execute a POST with a name and repository URL; copy the returned GUID.
6. Use that GUID for GET-by-ID, PUT and DELETE.
7. Verify the expected HTTP status and response body for each operation.

### Documentation quality gap

The observed OpenAPI document listed `200` for several operations whose handlers actually return `201`, `204`, `400` or `404`. This is a **documentation metadata gap**, not necessarily an endpoint execution failure. Add explicit response metadata such as `.Produces(...)` / `.ProducesProblem(...)` as appropriate and review the generated document.

### Security boundary

Keep Swagger UI development-only until an explicit decision is made about authenticated documentation access in other environments.

---

## Task 8. Containerise the API and integrate Docker Compose

### Objective and rationale

Containerisation packages the application with a defined runtime so the deployment is less dependent on the Ubuntu host's locally installed .NET SDK. Docker Compose also defines how the API and database run together in development.

### Multi-stage Docker build

The backend Dockerfile uses a .NET 10 SDK build stage and an ASP.NET Core 10 runtime stage. A representative implementation matching the agreed configuration is:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY InfraPulse.Api.csproj ./
RUN dotnet restore InfraPulse.Api.csproj
COPY . ./
RUN dotnet publish InfraPulse.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "InfraPulse.Api.dll"]
```

**Why two stages?** The SDK is required to compile and publish, but not to run the published API. The runtime stage avoids shipping the full SDK in the final image.

### Docker build context hygiene

`backend/.dockerignore` excludes local build artifacts and secrets, for example:

```dockerignore
bin/
obj/
.git/
.vs/
.vscode/
.env
.env.*
**/secrets.json
```

This reduces unnecessary context transfer and the chance of accidentally copying sensitive local files into an image. `.dockerignore` is not a substitute for proper secret management.

### Docker Compose design

The Compose configuration includes:

- **`postgres`** using `postgres:17`, a health check, a named data volume and loopback-only host port 5432.
- **`api`** built from `./backend/Dockerfile`, listening on port 8080 inside the container and mapped to loopback host port 5000.
- A dependency on PostgreSQL's **healthy** state before starting the API.
- An environment-specific database connection string using `Host=postgres` rather than `127.0.0.1`.

The project root `.env` provides the PostgreSQL password for development. It must be excluded from Git.

### Why the hostname changes in Docker

`127.0.0.1` inside the API container refers to the **API container**, not the PostgreSQL container. Compose service DNS allows the API to connect to `postgres:5432` on the internal network. This distinction is essential for multi-container applications.

### Verified deployment

```bash
cd ~/projects/InfraPulse
docker compose config --services
docker compose up -d --build api
docker compose ps
```

Observed service discovery:

```text
postgres
api
```

Observed container state:

```text
infrapulse-api       Up       127.0.0.1:5000->8080/tcp
infrapulse-postgres  Up (healthy) 127.0.0.1:5432->5432/tcp
```

The user subsequently reported that containerization worked. The detailed final HTTP test transcript for the containerized instance was not supplied.

### Useful operational commands

```bash
# Show service state
docker compose ps

# Inspect API logs
docker compose logs --tail=100 api

# Inspect database logs
docker compose logs --tail=100 postgres

# Rebuild and restart the API after code changes
docker compose up -d --build api

# Stop services without removing named volumes
docker compose down
```

**Never use `docker compose down -v` casually:** it can remove the PostgreSQL data volume.

### Deployment maturity and hardening

This is a successful **development containerisation milestone**, not a production-ready deployment. Before public exposure, add authentication/authorization, TLS termination, non-root runtime validation, secrets management, pinned image versions/digests, vulnerability scanning, resource limits, database backups, structured logging and health/readiness probes. `ASPNETCORE_ENVIRONMENT=Development` should not be used for a public production deployment.

---

## Task 9. Document, review, commit and publish to GitHub

### Objective and rationale

Documentation makes InfraPulse reproducible and auditable. Git history and pull requests show how the system evolved, provide review points and support safer collaboration. For a portfolio, this evidence is more persuasive than broad claims without source code or verification steps.

### Documentation deliverables

- Root `README.md`: product overview, prerequisites, quick start, architecture summary and documentation links.
- `docs/backend/phase-2.md`: this detailed implementation and verification record.
- Optional `docs/architecture/`: diagrams and architectural decisions as the platform grows.
- An `.env.example` containing **names and placeholders only**, never real credentials.

### Suggested quick-start section for the root README

```bash
# 1. Clone the repository and enter the project
git clone <YOUR_GITHUB_REPOSITORY_URL>
cd InfraPulse

# 2. Configure a local PostgreSQL password
# Create .env in the repository root with POSTGRES_PASSWORD=<strong-local-password>
# Never commit the real .env file.

# 3. Validate Compose configuration
docker compose config --quiet

# 4. Start API and database
docker compose up -d --build

# 5. Verify both services
docker compose ps
curl -i http://127.0.0.1:5000/api/health
curl -i http://127.0.0.1:5000/api/applications
```

Use the actual GitHub URL once confirmed. If the repository is private, explain how authorized contributors obtain access.

### Files to version-control

| Include | Exclude |
| --- | --- |
| `.slnx`, `.csproj`, `Program.cs`, `Models/`, `Data/`, `Migrations/` | `bin/`, `obj/` |
| `Dockerfile`, `.dockerignore`, `docker-compose.yml` | `.env`, `.env.*` containing credentials |
| Safe `appsettings.json`, `Properties/launchSettings.json` | Real passwords, access tokens, private keys |
| `README.md`, `docs/` | User Secrets and local secret exports |

**Review configuration files for embedded secrets before staging.** Git ignore rules do not remove secrets that have already been committed; rotate exposed credentials and remove them from history using an appropriate incident-response process if exposure occurs.

### Recommended branch and PR workflow

Use a stable `main` branch and short-lived feature branches, such as `feature/postgresql-integration` and `feature/api-containerization`. Phases are planning milestones, not necessarily permanent Git branches. Staging and production should be deployment environments, not automatically long-lived branches.

```bash
cd ~/projects/InfraPulse
git branch --show-current
git status --short
git diff --check

# Stage only reviewed implementation/documentation files
git add backend/Dockerfile backend/.dockerignore docker-compose.yml
git add docs/backend/phase-2.md README.md

git diff --cached --stat
git diff --cached

git commit -m "docs: document Phase 2 backend architecture and deployment"
git push -u origin HEAD
```

Adjust staged paths to actual changes. Open a pull request into `main` and verify the build/tests before merging. The user reported earlier PostgreSQL work committed; the final documentation push and merge have not yet been confirmed.

### Definition of done for Task 9

- [ ] All completed tasks accurately documented with implementation, rationale and verification.
- [ ] Root README links to this document and provides a tested quick start.
- [ ] `.env.example` and `.gitignore` reviewed.
- [ ] No secrets or generated build artifacts staged.
- [ ] Documentation and containerization changes committed.
- [ ] Feature branch pushed to the intended GitHub repository.
- [ ] Pull request reviewed and merged, or merge intentionally deferred and recorded.

---

## 3. Developer onboarding: reproduce the Phase 2 environment

### Prerequisites

- Linux/Ubuntu host with Docker Engine and Docker Compose plugin.
- Git and access to the InfraPulse repository.
- A free loopback host port 5000 for the API and 5432 for PostgreSQL, or adjusted port mappings.
- A local `.env` with `POSTGRES_PASSWORD` set to a strong unique value.
- For direct host development: compatible .NET 10 SDK and EF CLI tools.

### Option A: Docker Compose (recommended for reproducible development)

1. Clone the repository and inspect `docker-compose.yml`.
2. Create `.env` locally with the PostgreSQL password. Never publish it.
3. Validate the configuration:

   ```bash
   docker compose config --quiet
   docker compose config --services
   ```

4. Start the services:

   ```bash
   docker compose up -d --build
   ```

5. Check state and logs:

   ```bash
   docker compose ps
   docker compose logs --tail=100 api
   ```

6. Smoke-test the API:

   ```bash
   curl -i http://127.0.0.1:5000/api/health
   curl -i http://127.0.0.1:5000/api/applications
   ```

7. Open Swagger UI at `http://localhost:5000/swagger` through an SSH port forward if needed.

**Fresh database note:** On a completely new PostgreSQL volume, the database schema must be created by applying EF Core migrations. The current Compose setup does not demonstrate automatic migration on startup. Do not assume the `Applications` table exists simply because PostgreSQL is healthy. Use the migration procedure below with the development database and appropriate credentials.

### Option B: Run the API directly on Ubuntu

```bash
cd ~/projects/InfraPulse/backend
dotnet restore InfraPulse.Api.csproj
dotnet build InfraPulse.Api.csproj
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://127.0.0.1:5000
```

Configure `ConnectionStrings:DefaultConnection` using User Secrets or another appropriate development configuration provider. The host-run API connects to the published PostgreSQL port at `127.0.0.1:5432`. Do not run this host instance at the same time as the Compose API bound to host port 5000.

### Apply migrations to a fresh development database

```bash
cd ~/projects/InfraPulse/backend
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project InfraPulse.Api.csproj
```

This command uses the connection string available to the **host .NET process**, not the Compose API container's environment. Ensure it points to the intended development database before applying migrations.

### Verify data persistence

1. POST a new application through the API.
2. GET the collection and confirm the new GUID and name.
3. Restart the **API only**, not the database volume.
4. GET again and confirm the same record remains.
5. Optionally inspect the table:

   ```bash
   docker compose exec postgres psql -U infrapulse -d infrapulse -c 'SELECT "Id", "Name", "Status" FROM "Applications";'
   ```

---

## 4. Troubleshooting reference

| Symptom | Likely cause | Targeted check / response |
| --- | --- | --- |
| `MSB1011` when running `dotnet build` | Directory contains both solution and project files | Use `dotnet build InfraPulse.Api.csproj` or specify `.slnx` explicitly |
| `address already in use` on port 5000 | Another process/container owns the host port | `sudo ss -ltnp 'sport = :5000'`; stop only the identified old instance |
| `curl: (7) Failed to connect` | API not listening at the requested address/port | Check `docker compose ps`, API logs and host binding |
| `28P01` password authentication failed | API credentials differ from PostgreSQL's actual user password | Verify secret source; test TCP authentication; do not delete the volume |
| `docker compose` says no configuration file | Running outside the repository or missing Compose file | `cd ~/projects/InfraPulse`; inspect `docker-compose.yml` |
| `docker-compose.yml: directory` | Path was a directory rather than a YAML file | Inspect path type before renaming or replacing it |
| Swagger UI unavailable | UI package/middleware missing, wrong environment or no port forward | Check `/openapi/v1.json`, Swagger middleware and Remote SSH forwarding |
| API runs but no `Applications` table | Fresh DB has not received migrations | Apply EF migrations to the correct development database |
| Data disappears after API restart | In-memory code still used, wrong database, or volume lifecycle issue | Verify EF handlers, connection string, persisted table and volume |
| C# Doctor reports old SDK | VS Code extension host PATH differs from Bash PATH | Compare extension-host environment and active SDK; do not reinstall blindly |

---

## 5. Quality, security and operational maturity

Phase 2 proves a working development foundation. The following items should be planned before production exposure:

1. **Identity and access:** Authentication, role-based authorization and ownership checks on application records.
2. **Request contracts:** DTOs, URL validation, clear status enums, structured validation errors and API versioning.
3. **API documentation accuracy:** Explicit response metadata and consistent OpenAPI examples.
4. **Testing:** Unit tests, database integration tests, end-to-end CRUD tests and CI checks. Manual Swagger testing is not a substitute for automated regression tests.
5. **Secrets:** Development User Secrets are not a production secret store. Use an appropriate production secret provider and least-privilege database credentials.
6. **Database reliability:** Backups, restore drills, migration review, connection pooling and schema-change deployment strategy.
7. **Container security:** Run as a non-root user where feasible, pin/test base images, scan vulnerabilities, set resource limits and minimize exposed ports.
8. **Transport security:** HTTPS/TLS at an ingress or reverse proxy, plus secure internal network policy.
9. **Observability:** Structured logs, request correlation, metrics, tracing and readiness checks that include critical dependencies.
10. **Deployment control plane:** Define jobs, deployment state transitions, retries, rollback, idempotency and worker authorization before enabling infrastructure mutations.

### Recommended future acceptance tests

- API cannot read or modify another user's application without authorization.
- Invalid repository URLs and blank names are rejected consistently.
- A fresh environment can be initialized from source and migrations.
- A database backup can be restored into a clean environment.
- The application recovers from PostgreSQL restarts and reports dependency readiness accurately.
- CI builds the image and runs tests before merging or deploying.

---

## 6. Portfolio and stakeholder narrative

### For investors and product stakeholders

Phase 2 creates the application registry and persistence layer needed for a future infrastructure automation product. It reduces implementation risk by establishing a consistent API and reproducible development runtime. It is an enabling foundation, **not yet evidence of production deployment automation or customer traction**.

### For a CTO or technical lead

The design separates HTTP contracts, domain data, database access and container runtime configuration. EF migrations make schema evolution explicit; Compose provides a reproducible integration environment. The next architectural priorities are authorization, worker orchestration, automated testing, operational telemetry and production secret handling.

### For a DevOps engineer

The project demonstrates practical experience with Ubuntu, .NET CLI, Docker multi-stage builds, Compose service discovery, health checks, port binding, environment configuration, PostgreSQL volumes, EF migrations, log inspection and Git feature-branch delivery. Production-grade CI/CD and infrastructure deployment workflows remain future milestones.

### For a hiring manager

The work demonstrates end-to-end ownership of a backend foundation: installing and diagnosing tooling, implementing REST CRUD, integrating a relational database, troubleshooting authentication, verifying persistence, adding API discovery and packaging the application into containers. Each milestone has commands and observable evidence rather than unsupported claims.

---

## 7. Maintenance and change log

Update this document whenever an implementation changes. For each change record:

- **Date and task:** What milestone changed?
- **Reason:** Which user or operational problem does it solve?
- **Files changed:** Which source/configuration files were modified?
- **Behavior:** Which API, schema or runtime contract changed?
- **Verification:** Exact commands and observed results.
- **Risks:** Compatibility, migration, data or security implications.
- **Git reference:** Branch, commit and PR link when available.

### Initial record

| Item | Value |
| --- | --- |
| Milestone | Phase 2 backend foundation |
| Completed implementation | Tasks 1–8, as reported and evidenced above |
| Documentation | Detailed Phase 2 guide prepared |
| Git publication | Final documentation commit/push not yet confirmed |
| Next milestone | Finish Task 9 review/publication, then proceed to subsequent project phase |

---

## Appendix A. Repository checklist

Expected relevant files (confirm names against the current checkout):

```text
InfraPulse/
├── backend/
│   ├── Data/InfraPulseDbContext.cs
│   ├── Migrations/
│   ├── Models/Application.cs
│   ├── Properties/launchSettings.json
│   ├── Dockerfile
│   ├── .dockerignore
│   ├── InfraPulse.Api.csproj
│   ├── InfraPulse.slnx
│   ├── Program.cs
│   └── appsettings.json
├── docs/
│   ├── architecture/
│   └── backend/phase-2.md
├── docker-compose.yml
├── .gitignore
└── README.md
```

The runtime-generated `bin/`, `obj/`, local `.env`, User Secrets and PostgreSQL data volume are **not** source-code deliverables.

## Appendix B. API smoke-test checklist

- [ ] `GET /api/health` returns `200`.
- [ ] `GET /api/applications` returns `200`.
- [ ] POST valid application returns `201` and a GUID.
- [ ] GET by that GUID returns `200` and matching data.
- [ ] PUT updates allowed fields and returns `200`.
- [ ] DELETE returns `204`.
- [ ] GET deleted GUID returns `404`.
- [ ] Blank required fields return `400`.
- [ ] A registered record survives an API restart.
- [ ] OpenAPI JSON returns `200` and lists the intended routes.
- [ ] Swagger UI loads in development.
- [ ] Compose API and PostgreSQL services are running and PostgreSQL is healthy.

**End of Phase 2 implementation guide.**
