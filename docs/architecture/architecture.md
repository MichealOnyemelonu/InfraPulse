# InfraPulse Architecture

## System overview

```mermaid
flowchart TD
    U[User / Browser] --> F[Frontend: JavaScript + React]
    F --> A[Backend API: C# + ASP.NET Core]
    A --> DB[(PostgreSQL)]
    A --> Q[(Redis job queue)]
    Q --> W[Background worker: Python]
    W --> I[Infrastructure automation: Terraform / Ansible / Docker]
    I --> APP[Deployed applications]
    W --> DB
    A --> DB
```

## Component responsibilities

- **Frontend:** Dashboard, deployment forms and application status.
- **Backend API:** Handles requests, manages application records and queues deployment jobs.
- **PostgreSQL:** Stores application and deployment records.
- **Redis:** Queues background jobs for the worker.
- **Python worker:** Processes jobs, coordinates automation and records results.
- **Terraform:** Provisions infrastructure where needed.
- **Ansible:** Configures servers and automates deployment steps.
- **Docker:** Runs deployed applications in containers.
- **Deployed applications:** Services running on the lab infrastructure.

## Deployment flow

1. A user submits a deployment request through the web dashboard.
2. The API validates the request, stores its record and queues a job.
3. The worker processes the job and runs the required automation.
4. Infrastructure is provisioned or configured as needed, and the application is deployed.
5. The worker records the result; the dashboard retrieves status and access details through the API.

This is the target architecture. The initial implementation will deploy Docker containers on the Ubuntu lab VM; additional infrastructure targets can be added later.
