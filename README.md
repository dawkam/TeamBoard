# TeamBoard API

A REST API for team task boards, built with ASP.NET Core 10, EF Core and PostgreSQL. Boards contain tasks with a status and due date; the task list supports filtering and paging.

![Swagger UI](docs/swagger.png)

## Stack

- ASP.NET Core 10 Web API (controllers), OpenAPI, Swagger UI
- EF Core 10 + Npgsql, PostgreSQL in Docker, code-first migrations
- Options pattern with startup validation, user secrets
- Postman collection with tests (`postman/`)

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Docker](https://www.docker.com/products/docker-desktop/).

1. Start a PostgreSQL container with user and database `teamboard`, listening on port 5432.
2. Store the database password in user secrets of `TeamBoard.Api` under the key `DbPassword`.
3. Apply the migrations from `TeamBoard.Infrastructure` with `TeamBoard.Api` as the startup project (`Update-Database` in Package Manager Console).
4. Run `TeamBoard.Api` with the `https` profile.

Swagger UI: https://localhost:7135/swagger

## Endpoints

**Boards** `/api/boards`

| Method | Route | Responses |
|---|---|---|
| GET | `/api/boards` | 200 |
| GET | `/api/boards/{id}` | 200, 404 |
| POST | `/api/boards` | 201, 400, 409 |
| PUT | `/api/boards/{id}` | 204, 400, 404 |
| DELETE | `/api/boards/{id}` | 204, 404 |

**Tasks** `/api/boards/{boardId}/taskitems`

| Method | Route | Responses |
|---|---|---|
| GET | `?status=&page=&pageSize=` | 200, 400, 404 |
| GET | `/{taskId}` | 200, 404 |
| POST | `/` | 201, 400, 404, 409 |
| PUT | `/{taskId}` | 204, 400, 404 |
| DELETE | `/{taskId}` | 204, 404 |

409 is returned when the configured board or task limit is reached. Errors use `ProblemDetails`. Deleting a board deletes its tasks.

Example: `GET /api/boards/{boardId}/taskitems?status=InProgress&pageSize=2`

```json
{
  "items": [
    {
      "id": "019b2c4e-...",
      "title": "Prepare sprint demo",
      "status": "InProgress",
      "dueDate": "2026-12-20",
      "createdAt": "2026-12-14T10:15:00+00:00"
    }
  ],
  "page": 1,
  "pageSize": 2,
  "totalCount": 1
}
```

## Postman

Import both files from `postman/`, select the `TeamBoard Local` environment and run the collection in the Collection Runner. It creates its own data, tests the happy path and error cases (validation, unknown IDs, task accessed through the wrong board), and cleans up afterwards.

![Postman Collection Runner](docs/postman-runner.png)

## Structure

```
src/
  TeamBoard.Api             controllers, DTOs, mapping, Program.cs
  TeamBoard.Core            entities, repository interfaces, read models
  TeamBoard.Infrastructure  DbContext, EF configurations, repositories, migrations
postman/
```

References: Api → Core, Api → Infrastructure, Infrastructure → Core. Core has no dependencies on EF Core or ASP.NET Core.

## Implementation notes

- Controllers return DTOs (records), never EF entities.
- A task is always queried by `taskId` and `boardId` together, so a task ID used under another board returns 404 (IDOR protection).
- The task list runs two SQL queries: `COUNT` and the page. It projects to a summary model with `Select`, so unused columns aren't loaded. Sorting by `CreatedAt`, then `Id` keeps pages stable.
- Read queries use `AsNoTracking()`.
- Task status is stored as a string (`HasConversion<string>()`).
- IDs are UUID v7 (`Guid.CreateVersion7`), which are time-ordered and index-friendly.
- Repositories are registered as scoped, matching `DbContext`.
- The connection string in `appsettings.json` has no password; it is added from user secrets at startup.
- The board and task limits use count-then-insert, so two concurrent requests can exceed the limit by one. Acceptable for a soft limit; a hard limit would need a transaction or a database constraint.

