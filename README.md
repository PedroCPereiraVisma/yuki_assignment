# Yuki Assignment - Blog API

A small RESTful blog API built for the Yuki backend technical test. It exposes endpoints to
create a post and to fetch a post by id (optionally including its author), plus a supporting
endpoint to list authors.

The solution is written in **C# / .NET 10**, uses **SQL Server** for database persistence, built around **Docker** support, and is covered by a test suite with **100% line coverage** of the actual code.

---

## Table of contents

- [Architecture](#architecture)
- [Tech stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Running the application](#running-the-application)
- [API reference](#api-reference)
- [Swagger / OpenAPI](#swagger--openapi)
- [Seed data](#seed-data)
- [Running the tests](#running-the-tests)
- [Code coverage](#code-coverage)
- [Configuration reference](#configuration-reference)
- [Project layout](#project-layout)

---

## Architecture

The code follows **Hexagonal Architecture (Ports & Adapters)** with **CQRS**:


| Project | Responsibility | Depends on |
| --- | --- | --- |
| `YukiAssignmentBlog.Domain` | Entities (`Post`, `Author`) and **ports** (`IPostRepository`, `IAuthorRepository`). No framework dependencies. | - |
| `YukiAssignmentBlog.Application` | Use cases as **commands** and **queries** with their handlers (`CreatePostCommandHandler`, `GetPostByIdQueryHandler`, `GetAllAuthorsQueryHandler`) and DTOs. | Domain |
| `YukiAssignmentBlog.Infrastructure` | EF Core adapters: `BlogDbContext`, repository implementations, entity configurations, migrations, seeding. | Domain |
| `YukiAssignmentBlog.API` | ASP.NET Core controllers, dependency injection wiring, serialization, OpenAPI. | Application, Infrastructure |

**CQRS** - writes and reads are separated into explicit `ICommandHandler<,>` and
`IQueryHandler<,>` abstractions. Controllers are thin: they translate HTTP into a command/query,
dispatch it, and map the result back to an HTTP response.

**Extensible serialization** - the API negotiates the response format from the `Accept` header.
JSON is the default format; XML is enabled for the API responses with the `Accept` header.

---

## Tech stack

- .NET 10 / ASP.NET Core
- Entity Framework Core 10 (SQL Server provider)
- SQL Server 2022
- Docker & Docker Compose
- xUnit, Moq, `Microsoft.AspNetCore.Mvc.Testing`, Testcontainers (SQL Server)
- coverlet + ReportGenerator for coverage

---

## Prerequisites

**Docker Desktop is the main requirement** - it runs the app (both options below) and the
tests (Testcontainers spins up SQL Server on demand).

There is also the following dependencies required for certain actions and/or developement.

- **.NET 10 SDK** - only to run the tests and coverage from the command line.
- **Visual Studio 2022 or newer** - only to run/debug via Option 2.

> Command-line commands below are run from the main solution folder `YukiAssignmentBlog`

---

## Running the application

There are **two main ways** to run the app. Both use Docker, both start SQL Server **and** the API,
both apply EF Core migrations and seed sample data on startup, and both serve by default on the **same URLs**:

- **API:** <http://localhost:8080>
- **Swagger UI:** <http://localhost:8080/swagger>
- **SQL Server:** `localhost,1433` (user `sa`, password `YukiBlog123!`, database `YukiBlog`)

### Option 1 - Docker from the command line

```bash
docker-compose up --build
```

To stop and remove the containers (and reset the database):

```bash
docker-compose down -v
```

### Option 2 - Docker from Visual Studio

Open `YukiAssignmentBlog.slnx`, select **docker-compose** as the startup project, and press
**F5** / **Ctrl+F5**. Visual Studio builds the images, starts both containers, seeds the database,
and attaches the debugger to the API - reachable at the same <http://localhost:8080>.

---

## API reference

Routes are case-insensitive (`/post` and `/Post` are equivalent).

### Create a post

```
POST /post
Content-Type: application/json
```

```json
{
  "authorId": 1,
  "title": "Getting started with .NET",
  "description": "A short intro",
  "content": "Full body of the post..."
}
```

- **201 Created** with the new post in the body and a `Location` header pointing at the new resource.
- **400 Bad Request** if `authorId` does not reference an existing author.

```bash
curl -X POST http://localhost:8080/post -H "Content-Type: application/json" -d "{\"authorId\":1,\"title\":\"Hello\",\"description\":\"desc\",\"content\":\"body\"}"
```

### Get a post by id

```
GET /post/{id}
GET /post/{id}?includeAuthor=true
```

- **200 OK** with the post. When `includeAuthor=true`, the `author` object is populated.
- **404 Not Found** if the post does not exist.

```bash
curl http://localhost:8080/post/1
curl "http://localhost:8080/post/1?includeAuthor=true"
```

### List authors

```
GET /author
```

- **200 OK** with the list of authors.

```bash
curl http://localhost:8080/author
```

### Requesting XML

Every endpoint honours the `Accept` header. Ask for `application/xml` to get an XML response
instead of JSON:

```bash
curl -H "Accept: application/xml" http://localhost:8080/author
```

> Note: XML is supported for **responses**. Request bodies are sent as JSON.

---

## Swagger / OpenAPI

Interactive API docs (Swagger UI) are available at <http://localhost:8080/swagger>.

The raw OpenAPI document is served at <http://localhost:8080/openapi/v1.json>.

---

## Seed data

On first startup the database is seeded (only if empty) with three authors and two posts:

| Id | Name |
| --- | --- |
| 1 | Samuel Colt |
| 2 | Annie Oakley |
| 3 | Eugene Stoner |

Seeding is idempotent - running it again against a populated database does nothing.

---

## Running the tests

The test suite uses three kinds of tests:

- **Unit tests** - test Logic Units in isolation, with dependencies mocked (Moq).
- **Controller tests** - verify the HTTP contract (status codes, mapping) without running the server.
- **Integration tests** - the full stack over real HTTP (`WebApplicationFactory`) against a
  **real SQL Server** started on demand with **Testcontainers**, covering JSON and XML.

> **Docker must be running** to execute the tests - Testcontainers starts a throwaway SQL Server
> container. The first run pulls the SQL Server image and will take longer.

Run all tests:

```bash
dotnet test YukiAssignmentBlog.slnx
```

---

## Code coverage

Coverage is collected with **coverlet** (configured in `coverlet.runsettings`) and turned into a
readable report with **ReportGenerator**.

Install the report tool once:

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
```

Generate the report after a coverage run:

```bash
dotnet test YukiAssignmentBlog.slnx --settings coverlet.runsettings
reportgenerator -reports:"**/TestResults/**/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:"Html;TextSummary"
```

Then open `coveragereport/index.html` (or read `coveragereport/Summary.txt`).

> Tip: delete stale results first so old runs aren't merged into the report -
> `Remove-Item -Recurse -Force .\YukiAssignmentBlog.Tests\TestResults, .\coveragereport`.

**What is excluded and why** (`coverlet.runsettings`):

- **EF Core migrations** - generated scaffolding, not hand-written code.
- **The test assembly** itself.
- **Generated code** (`GeneratedCodeAttribute`) - e.g. the OpenAPI source generator's output.

With those exclusions the hand-written code sits at **100% line coverage**.

---

## Configuration reference

The database connection string is read from `ConnectionStrings:DefaultConnection`. Which value
applies depends on how you run the app:

| How you run it | `ASPNETCORE_ENVIRONMENT` | Connection string source | Server |
| --- | --- | --- | --- |
| Docker via CLI (`docker-compose up`) | `Production` (set in `docker-compose.yml`) | `ConnectionStrings__DefaultConnection` env var in `docker-compose.yml` | `sqlserver` |
| Docker via Visual Studio | `Development` (set in `docker-compose.override.yml`) | same env var from `docker-compose.yml` | `sqlserver` |
| Local, no Docker (app on host, SQL in Docker) | `Development` | `appsettings.Development.json` | `localhost,1433` |

> Note: environment variables take precedence over `appsettings*.json`. That's why the Visual
> Studio run is in the `Development` environment yet still connects to `sqlserver` (not
> `localhost`) — the connection-string **env var** from `docker-compose.yml` overrides
> `appsettings.Development.json`.

SQL Server credentials in every case: user `sa`, password `YukiBlog123!`, database `YukiBlog`.

---

## Project layout

```
YukiAssignmentBlog/
├─ docker-compose.yml
├─ coverlet.runsettings
├─ YukiAssignmentBlog.slnx
├─ YukiAssignmentBlog.Domain/          # entities + ports (core)
├─ YukiAssignmentBlog.Application/     # commands, queries, handlers, DTOs
├─ YukiAssignmentBlog.Infrastructure/  # EF Core, repositories, migrations, seeding
├─ YukiAssignmentBlog.API/             # controllers, DI, serialization, OpenAPI
└─ YukiAssignmentBlog.Tests/           # unit tests + integration tests
```
