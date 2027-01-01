### InfraPulse

#### InfraPulse is an infrastructure automation and application deployment platform designed to simplify how developers and DevOps teams deploy, monitor, and manage applications through a unified web dashboard, CLI, and REST API.

#### Currently in MVP development, InfraPulse has a functional ASP.NET Core backend with application management APIs, PostgreSQL persistence, and Docker-based deployment. Infrastructure automation, monitoring, and web dashboard capabilities are planned for subsequent development phases.


## Backend

InfraPulse uses **ASP.NET Core 10 (C#)** to provide RESTful
APIs for application registration, management, and persistent storage.

The backend serves as the foundation of InfraPulse's application
management platform. It is designed to support integration with
the React dashboard, CLI, PostgreSQL database, and future
infrastructure automation services.

### Backend Architecture and Implementation

The following components have been implemented as part of Phase 2.

#### Core Backend Foundation

- [.NET 10 SDK Setup](docs/backend/phase2.md#task-1-verify-net-sdk-installation)
  - Establishes the .NET development environment required
    to build and run the backend.

- [C# Solution Structure](docs/backend/phase2.md#task-2-create-the-c-solution)
  - Organizes the backend project and supports future
    expansion into additional .NET projects.

- [ASP.NET Core Web API](docs/backend/phase2.md#task-3-create-the-aspnet-core-web-api-project)
  - Provides the HTTP API through which clients
    communicate with InfraPulse.

#### Application Management

- [Application Data Model](docs/backend/phase2.md#task-4-create-the-application-model)
  - Defines application identifiers, names, repository
    URLs, statuses, and creation timestamps.

- [Application Management REST API](docs/backend/phase2.md#task-5-implement-application-management-endpoints)
  - Register applications.
  - Retrieve registered applications.
  - Update application information.
  - Delete registered applications.

#### Database and Persistence

- [PostgreSQL Integration](docs/backend/phase2.md#task-6-connect-postgresql-and-persist-application-records)
  - PostgreSQL 17 database.
  - Entity Framework Core and Npgsql.
  - Database migrations.
  - Persistent application storage.

#### API Documentation and Testingeneration.

#### Containerisation

- docs/backend/phase2.md#task-8-containerise-the-api-and-integrate-docker-compose
  - Multi-stage Docker builds.
  - Containerised ASP.NET Core API.
  - PostgreSQL container integration.
  - Persistent database volumes.
  - Docker Compose networking.

### API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/health` | Check API availability |
| GET | `/api/applications` | Retrieve applications |
| GET | `/api/applications/{id}` | Retrieve an application |
| POST | `/api/applications` | Register an application |
| PUT | `/api/applications/{id}` | Update an application |
| DELETE | `/api/applications/{id}` | Delete an application |

### Technical Documentation

For detailed implementation explanations, architecture,
configuration, verification, and troubleshooting:

**[InfraPulse Phase 2: Complete Backend Documentation](docs/backend/phase2.md)**