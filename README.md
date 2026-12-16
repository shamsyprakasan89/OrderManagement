# OrderManagement

An ASP.NET Core (.NET 11) Web API for managing customer orders: CRUD with validation, JWT authentication, SQL Server through EF Core, paging and filtering, global error handling and logging, with unit tests.

## Run it

**Prerequisites:** .NET 11 SDK, SQL Server LocalDB (ships with Visual Studio) or any SQL Server, and the EF tool if you want to manage migrations (`dotnet tool install -g dotnet-ef`).

```powershell
dotnet run --project OrderManagement.API --launch-profile http
```

In Development the app applies migrations on startup (`Database:MigrateOnStartup`), creating the `OrderManagementDb` database with five sample orders and two users:

| Username | Password    | Role  |
|----------|-------------|-------|
| admin    | `Admin123!` | Admin |
| user     | `User123!`  | User  |

- Swagger UI: http://localhost:5208/swagger (click **Authorize** and paste a token)
- OpenAPI JSON: http://localhost:5208/openapi/v1.json
- Ready-made requests: [OrderManagement.API/OrderManagement.API.http](OrderManagement.API/OrderManagement.API.http) (Visual Studio / VS Code REST Client)

To use another SQL Server, change `ConnectionStrings:DefaultConnection` in `appsettings.json` (or set the `ConnectionStrings__DefaultConnection` environment variable).

Apply migrations by hand instead of on startup:

```powershell
dotnet ef database update -p OrderManagement.Infrastructure -s OrderManagement.API
```

Run the tests:

```powershell
dotnet test
```

## Endpoints

| Method | Route                  | Auth            | Success | Errors             |
|--------|------------------------|-----------------|---------|--------------------|
| POST   | `/api/auth/login`      | anonymous       | 200     | 400, 401           |
| GET    | `/api/auth/me`         | any token       | 200     | 401                |
| GET    | `/api/orders`          | anonymous       | 200     | 400                |
| GET    | `/api/orders/{id}`     | anonymous       | 200     | 404                |
| POST   | `/api/orders`          | any token       | 201 + `Location` | 400, 401  |
| PUT    | `/api/orders/{id}`     | any token       | 200     | 400, 401, 404, 409 |
| DELETE | `/api/orders/{id}`     | **Admin** role  | 204     | 401, 403, 404      |

### List query parameters

| Parameter    | Meaning                                                          | Default     |
|--------------|------------------------------------------------------------------|-------------|
| `page`       | 1-based page number                                              | 1           |
| `pageSize`   | 1–100                                                            | 10          |
| `search`     | contains-match on order number, customer name or email          | –           |
| `status`     | `Pending`, `Processing`, `Shipped`, `Delivered`, `Cancelled`     | –           |
| `fromDate` / `toDate` | order date range (UTC, inclusive)                       | –           |
| `minTotal` / `maxTotal` | order total range                                     | –           |
| `sortBy`     | `orderDate`, `total`, `customerName`, `orderNumber`              | `orderDate` |
| `descending` | `true` / `false`                                                 | `true`      |

The response is `{ items, page, pageSize, totalCount, totalPages, hasPreviousPage, hasNextPage }`; the total is also sent in an `X-Total-Count` header.

Example: `GET /api/orders?search=alice&status=Pending&sortBy=total&descending=false&page=1&pageSize=5`

### Errors

Every error is an RFC 9457 `application/problem+json` body with a `traceId`. Validation failures list each field:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "CustomerEmail": ["'Customer Email' is not a valid email address."] },
  "traceId": "0HN..."
}
```

## Project layout

```
OrderManagement.Domain          Entities (Order, OrderItem, User), OrderStatus, business rules. No dependencies.
OrderManagement.Application     DTOs, FluentValidation validators, OrderService/AuthService,
                                and the interfaces infrastructure must implement (repositories, hasher, token service).
OrderManagement.Infrastructure  EF Core DbContext, entity configurations, migrations, seed data,
                                repositories, PBKDF2 password hasher, JWT token service.
OrderManagement.API             Controllers, JWT bearer setup, global exception handler,
                                request logging, OpenAPI/Swagger, composition root (Program.cs).
OrderManagement.Tests           xUnit + Moq unit tests; EF in-memory provider for repository queries.
```

Dependencies point inward: API → Application ← Infrastructure, and everything → Domain. The Application layer never references EF Core or ASP.NET Core.

## Design choices

- **Clean architecture, kept small.** Four projects so each concern has one home, but no MediatR/CQRS: one `OrderService` is enough for this size and easier to follow.
- **Rich domain model.** `Order` owns its items through a private collection and keeps `TotalAmount` correct itself. It enforces the rules: quantity must be positive, an order can't move back in status (except to `Cancelled`), and `Delivered`/`Cancelled` orders are locked. Breaking a rule throws `DomainException`, which the API returns as **409 Conflict**.
- **Stored total.** `TotalAmount` is saved as a column (and indexed fields back the filters) so the list endpoint can filter and sort by it in SQL without loading items.
- **Validation in the application layer.** FluentValidation validators run inside the services (`ValidateAndThrowAsync`), so the same rules apply however the service is called and are unit-testable without HTTP. The exception handler turns `ValidationException` into a 400 `ValidationProblemDetails`.
- **DTOs at the boundary.** Entities never leave the application layer. Create and update have separate request types; the list returns a lighter `OrderSummaryDto`. `PUT` is a full replace of customer details, items and status.
- **Global exception handling.** One `IExceptionHandler` maps `ValidationException` → 400, `NotFoundException` → 404, `DomainException` → 409 and anything else → 500 (stack trace only in Development). Expected failures log at Information; unexpected ones log at Error with the exception.
- **Logging.** Built-in `ILogger` with structured messages: a middleware logs one line per request (method, path, status, duration), services log creates/updates/deletes and failed logins, and EF SQL is logged in Development.
- **Authentication.** `POST /api/auth/login` checks a PBKDF2-SHA256 hash (100k iterations, random salt, constant-time compare) and issues an HMAC-SHA256 JWT with name and role claims. Reads are public; creating and updating need any valid token; deleting needs the `Admin` role, so both authentication (401) and authorization (403) are shown.
- **Seed data.** Orders are seeded with `HasData`, so they live in the migration and are identical everywhere. Users are seeded at startup from `SeedUsers` config because salted hashes can't be fixed values in a migration.
- **UTC everywhere.** All dates are stored as UTC and read back marked as UTC.
- **Enums as strings** in both JSON and the `Status` column, for readability.

## Configuration and secrets

`appsettings.Development.json` holds a development-only JWT signing key and the demo user passwords. In any other environment supply your own, for example:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "<a random string of at least 32 characters>" --project OrderManagement.API
```

or the environment variable `Jwt__SigningKey`. The app refuses to start if the key is missing or shorter than 32 characters. `Database:MigrateOnStartup` is `false` outside Development; run migrations as a deployment step there.
