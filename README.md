# CRN Technical Assessment — Product API

A RESTful CRUD API over **Products** (and their related **Items**), built with ASP.NET Core 8
and a layered (Clean Architecture-style) project structure, as requested in the assessment brief.

## 1. Tech stack

| Concern            | Choice                                                              |
|---------------------|----------------------------------------------------------------------|
| Framework            | .NET 8 / ASP.NET Core Web API                                       |
| Database              | SQL Server + EF Core (Docker container in `docker-compose.yml`)     |
| Auth                  | JWT access tokens + refresh tokens                                  |
| Validation            | FluentValidation                                                    |
| API docs               | Swagger / OpenAPI (Swashbuckle), with a "Bearer" auth button       |
| Logging                | Serilog (console)                                                   |
| Testing                | xUnit + Moq + FluentAssertions                                      |
| Containerization        | Docker + Docker Compose                                             |

## 2. Project structure

```
CRN-Product-API/
├── src/
│   ├── API/              # Controllers, middleware, DI wiring, Program.cs
│   ├── Application/       # DTOs, service interfaces/implementations, validators, mapping
│   ├── Domain/             # Entities (Product, Item), domain exceptions
│   └── Infrastructure/      # EF Core DbContext, repositories, JWT service, logging config
├── tests/
│   ├── Application.Tests/   # Unit tests for ProductService (Moq)
│   ├── Infrastructure.Tests/ # Repository tests against EF Core InMemory
│   └── API.Tests/             # End-to-end HTTP tests via WebApplicationFactory
└── docker-compose.yml
```

This mirrors the classic **Domain → Application → Infrastructure → API** dependency direction:
Domain has no dependencies, Application depends only on Domain, Infrastructure implements
Application's interfaces, and API wires everything together. That's the main thing to point to
if asked "why is it structured this way" — inner layers don't know about outer layers, so the
database or web framework could be swapped without touching business logic.

**Folders in the brief's structure that aren't present here, on purpose:** `Domain/Enums`,
`Domain/Events`, and `Infrastructure/Services` (external service integrations). With only two
entities and no async workflows or third-party integrations in scope, there was nothing real to
put in them — adding empty/placeholder files would just be structure for its own sake. Worth
having this answer ready if asked in review.

## 3. Requirement checklist (what's implemented, where)

| Assessment item | Status | Where |
|---|---|---|
| .NET 8, ASP.NET Core Web API | ✅ | whole solution |
| SQL Server + EF Core | ✅ | `Infrastructure/Data`, `docker-compose.yml` |
| JWT with refresh token strategy | ✅ | `Infrastructure/Identity/JwtTokenService.cs`, `AuthController` |
| xUnit, Moq, WebApplicationFactory | ✅ | `tests/Application.Tests` (Moq), `tests/API.Tests` (WebApplicationFactory) |
| Swagger/OpenAPI (Swashbuckle) | ✅ | `AddSwaggerDocumentation()`, includes XML doc comments |
| Docker + Docker Compose | ✅ | `src/API/Dockerfile`, `docker-compose.yml` |
| Structured logging | ✅ | Serilog, configured in `Infrastructure/Logging/SerilogConfigurator.cs` |
| CRUD on Products | ✅ | `ProductsController` |
| Consistent error response format | ✅ | `ExceptionHandlingMiddleware` |
| Get related resources (Product → Items) | ✅ | `GET /api/v1/products/{id}/items` |
| Given `Product`/`Item` table structure | ✅ | matched exactly in EF configurations, incl. nullability |
| Error handling middleware | ✅ | `API/Middleware/ExceptionHandlingMiddleware.cs` |
| FluentValidation | ✅ | `Application/Validators`, called explicitly in each controller action |
| API versioning | ✅ | URL-segment versioning (`/api/v1/...`) |
| Service layer | ✅ | `Application/Services` |
| Repository pattern + EF Core | ✅ | `Infrastructure/Data/Repositories`, `UnitOfWork` |
| Unit tests (xUnit/Moq) | ✅ | `tests/Application.Tests` |
| `AsNoTracking()` on reads | ✅ | every read-only repository query |
| Indexing strategy | ✅ | `ProductName` and `Item.ProductId` indexes |
| Pagination on collections | ✅ | `PagedResult<T>`, `?page=&pageSize=` on both list endpoints |
| Response compression | ✅ | `AddResponseCompression()` / `UseResponseCompression()` |
| Async/await throughout | ✅ | every repository/service/controller method |
| JWT auth, short-lived access + refresh rotation | ✅ | `JwtTokenService` (30-min access token, rotated refresh token) |
| Role-based authorization on sensitive operations | ✅ | `[Authorize(Roles = "Admin")]` on both `DELETE` endpoints |
| Input validation on all endpoints | ✅ | `Create`/`Update` actions on both controllers |
| CORS policy | ✅ | `AddCors` (open policy — flagged below as dev-only) |
| HTTPS / TLS | ✅ | `UseHttpsRedirection()` enabled; real TLS termination normally sits in front of the container |
| Security headers | ✅ | `SecurityHeadersMiddleware.cs` |
| Swagger docs for all endpoints | ✅ | XML doc comments wired into Swagger UI |
| Documented auth flow / setup / deployment (high level) | ✅ | sections 5–6 and 9 of this README |
| Docker setup | ✅ | `Dockerfile` + `docker-compose.yml` |

One honest caveat worth flagging yourself if asked: the CORS policy (`AllowAnyOrigin`) is wide
open, which is normal for a local assessment build but would be scoped to specific origins in
production — the README says as much next to the policy in `Program.cs`.

## 4. Running it locally (Docker — recommended)

**Prerequisite:** Docker Desktop installed and running.

```bash
docker compose up --build
```

This starts two containers:
- `sqlserver` — SQL Server 2022, with a health check so the API waits for it to be ready.
- `api` — the Web API, listening on **http://localhost:8080**.

On first startup the API calls `EnsureCreated()`, which creates the `CrnProductApiDb`
database and its tables automatically from the EF Core model — no manual migration step needed.

Once it's up, open:
- **Swagger UI:** http://localhost:8080/swagger

That's the screenshot to take for the submission — Swagger UI open, showing the endpoints.

## 5. Running it without Docker (optional)

Requires the .NET 8 SDK and a reachable SQL Server instance.

```bash
# from the repo root
dotnet restore
# update src/API/appsettings.json -> ConnectionStrings:DefaultConnection to point at your SQL Server
dotnet run --project src/API
```

## 6. Authenticating

There's no user table in this assessment's schema, so login checks against a single demo
user defined in `appsettings.json` under `"DemoUser"` (default: `admin` / `Passw0rd!`).

```bash
curl -X POST http://localhost:8080/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Passw0rd!"}'
```

This returns `{ accessToken, refreshToken, expiresInSeconds }`. Use the `accessToken` in
Swagger's **Authorize** button, or as a `Authorization: Bearer <token>` header for
`/api/v1/products` and `/api/v1/items` endpoints, which all require authentication.
The token also carries a `role: Admin` claim (the only role this demo user has) — the two
`DELETE` endpoints additionally require that role, to demonstrate role-based authorization
on sensitive operations. Every other endpoint just needs a valid token.

Use `POST /api/v1/auth/refresh` with `{ "refreshToken": "..." }` to get a new token pair
once the access token expires, without logging in again.

## 7. Endpoints

| Method | Route                          | Description                          |
|--------|----------------------------------|----------------------------------------|
| POST   | `/api/v1/auth/login`              | Get an access + refresh token          |
| POST   | `/api/v1/auth/refresh`             | Exchange a refresh token for new tokens |
| GET    | `/api/v1/products?page=&pageSize=`  | Paged list of products                |
| GET    | `/api/v1/products/{id}`              | Get one product (with its items)      |
| GET    | `/api/v1/products/{id}/items`         | Items belonging to a product          |
| POST   | `/api/v1/products`                     | Create a product                     |
| PUT    | `/api/v1/products/{id}`                 | Update a product                     |
| DELETE | `/api/v1/products/{id}`                  | Delete a product (requires Admin role)  |
| GET    | `/api/v1/items?page=&pageSize=`           | Paged list of items                |
| GET    | `/api/v1/items/{id}`                       | Get one item                       |
| POST   | `/api/v1/items`                             | Create an item                    |
| PUT    | `/api/v1/items/{id}`                         | Update an item                   |
| DELETE | `/api/v1/items/{id}`                          | Delete an item (requires Admin role) |

All routes are prefixed `api/v1/...` — a deliberately simple, explicit form of API
versioning (a new `v2` folder/route prefix could be added later without touching v1).

## 8. Running the tests

```bash
dotnet test
```

- **Application.Tests** — mocks `IUnitOfWork` with Moq to test `ProductService`'s business
  logic in isolation (audit fields set correctly, `NotFoundException` thrown for missing IDs, etc.).
- **Infrastructure.Tests** — runs the real repository code against EF Core's InMemory
  provider, so no SQL Server is needed to test paging/filtering/relationships.
- **API.Tests** — spins up the whole app in-memory via `WebApplicationFactory<Program>` and
  makes real HTTP calls (login → use token → CRUD a product), swapping SQL Server for
  InMemory so the tests are self-contained.

## 9. Design decisions worth being able to explain

- **Manual mapping instead of AutoMapper** (`Application/Mapping/*Extensions.cs`): for two
  small entities, a hand-written `ToDto()` extension method is just as quick to write and much
  easier to step through / explain than a mapping profile, with zero "magic".
- **Repository + Unit of Work pattern**: controllers → services → `IUnitOfWork` → repositories
  → `DbContext`. Services never talk to EF Core directly, which is what makes the
  `Application.Tests` project able to mock persistence entirely.
- **Global exception middleware** (`API/Middleware/ExceptionHandlingMiddleware.cs`): a single
  place turns `NotFoundException` → 404 and FluentValidation failures → 400, instead of
  try/catch blocks scattered across controllers.
- **Action filter for logging** (`API/Filters/ActionLoggingFilter.cs`): demonstrates a
  cross-cutting concern implemented once, applied to controllers via `[ServiceFilter]`.
- **Refresh tokens kept in memory**: enough to prove out the login → refresh flow for this
  assessment. A production system would persist them (DB/Redis) so they survive an app
  restart and can be explicitly revoked — worth mentioning if asked.
- **`AsNoTracking()`** is used on every read-only query (paged lists, `GetByIdWithItemsAsync`)
  since EF Core doesn't need to track entities it's only going to serialize and return.
- **No cascade delete on Item→Product**: the assessment's raw `CREATE TABLE` doesn't specify
  `ON DELETE CASCADE`, so this mirrors SQL Server's default (`NO ACTION`) instead of assuming
  cascade behaviour that wasn't asked for. Deleting a product that still has items returns a
  `409 Conflict` instead of a raw database error.

## 10. Submission reminder

Per the assessment instructions: **do not** push this code into the assessment's own
repository — create your **own public GitHub repo**, push this project there, and share
that link in your reply email (with the required subject line).
