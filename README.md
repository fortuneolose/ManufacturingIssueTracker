# Manufacturing Issue Tracker

Manufacturing Issue Tracker is a small ASP.NET Core Web API for recording and tracking production issues in a manufacturing environment. It is designed as a portfolio-ready graduate software engineering project: simple enough to explain clearly, but realistic enough to show REST API design, EF Core persistence, validation, tests, and CI.

## Tech Stack

- C# and ASP.NET Core Web API
- Entity Framework Core
- SQLite
- xUnit unit and integration tests
- Native ASP.NET Core OpenAPI support
- GitHub Actions CI

## Project Structure

```text
ManufacturingIssueTracker.Api/
  Controllers/       HTTP endpoints for manufacturing issues
  Data/              EF Core DbContext and database mapping
  DTOs/              Request, response, and filter contracts
  Models/            Domain model and priority/status enums
  Services/          Business logic used by controllers

ManufacturingIssueTracker.UnitTests/
  Service-level tests for create, update, filtering, and delete behavior

ManufacturingIssueTracker.IntegrationTests/
  API tests that exercise the HTTP pipeline with in-memory SQLite
```

The app keeps the architecture intentionally lightweight. Controllers handle HTTP concerns, services contain the issue workflow logic, EF Core handles persistence, and DTOs keep API contracts separate from the database entity.

## Issue Fields

Each manufacturing issue has:

- `id`
- `title`
- `description`
- `productionArea`
- `priority`: `Low`, `Medium`, `High`, `Critical`
- `status`: `Open`, `InProgress`, `Resolved`, `Closed`
- `createdAt`
- `updatedAt`
- `rootCause`
- `resolutionNotes`

## Setup

Prerequisite: .NET 10 SDK.

```bash
git clone <your-repository-url>
cd ManufacturingIssueTracker
dotnet restore
dotnet build
dotnet run --project ManufacturingIssueTracker.Api
```

By default, the API uses a local SQLite database named `manufacturing-issues.db`. The database is created automatically on startup.

## OpenAPI

Run the API in the Development environment and open:

```text
http://localhost:<port>/openapi/v1.json
```

The OpenAPI document can be used with Swagger UI, Postman, or other API clients.

## API Examples

Create an issue:

```http
POST /api/issues
Content-Type: application/json

{
  "title": "Line stoppage at filler",
  "description": "Operators reported repeated rejects and a short line stoppage.",
  "productionArea": "Filling",
  "priority": "High",
  "status": "Open",
  "rootCause": null,
  "resolutionNotes": null
}
```

Get all issues:

```http
GET /api/issues
```

Filter issues:

```http
GET /api/issues?priority=High&status=Open&productionArea=Filling&search=reject
```

Get one issue:

```http
GET /api/issues/1
```

Update an issue:

```http
PUT /api/issues/1
Content-Type: application/json

{
  "title": "Line stoppage at filler",
  "description": "Maintenance replaced a worn sensor and restarted the line.",
  "productionArea": "Filling",
  "priority": "Medium",
  "status": "Resolved",
  "rootCause": "Worn photoelectric sensor",
  "resolutionNotes": "Sensor replaced and checked during startup."
}
```

Delete an issue:

```http
DELETE /api/issues/1
```

## Validation and Errors

The API validates request bodies and returns clear `400 Bad Request` validation responses when fields are missing, too short, too long, or use unsupported enum values.

Missing issues return `404 Not Found` with a `ProblemDetails` response that includes the missing issue id.

## Testing

Run all tests:

```bash
dotnet test
```

The unit tests cover service/business logic. The integration tests use `WebApplicationFactory` and SQLite in-memory mode to test the main API endpoints without writing to the local development database.

## CI

GitHub Actions runs on push and pull request:

```text
dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity normal
```

## Manufacturing Relevance

Manufacturing software often needs to capture production interruptions, quality issues, corrective actions, and root-cause information. This project models that workflow in a compact way:

- Production teams can create issues when defects, stoppages, or process deviations occur.
- Engineers can filter by area, priority, or status to focus on active problems.
- Root cause and resolution notes support continuous improvement and auditability.
- The service layer makes it easy to explain where business rules would be added in a real manufacturing execution or quality system.
