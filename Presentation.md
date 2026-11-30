# GarageLog (https://github.com/lekao38BVB/GarageLog.git)
## Vehicle Maintenance & Service Tracker

### A .NET 10, Angular, SQL Server, and .NET Aspire solution

- Personal vehicle maintenance tracking
- Secure user-owned data
- Separate Identity API and Garage API
- Angular client orchestrated with .NET Aspire
- Modern ADO.NET persistence through `DbDataSource`

---

## 1. The Problem

Vehicle owners need one place to:

- Register and authenticate securely
- Manage their vehicles and current mileage
- Record maintenance history
- Track service dates, mileage, categories, and costs
- Keep each user's data isolated from every other user

The domain is intentionally familiar:

```text
User
 └── Vehicles
      └── MaintenanceRecords
```

---

## 2. Requirements That Shaped the Architecture

Two constraints were fixed requirements:

### Separate APIs

- `GarageLog.Identity.Api`
  - Registration
  - Login
  - JWT issuance
- `GarageLog.Api`
  - Protected vehicle operations
  - Protected maintenance-record operations

### ADO.NET (cannot use Entity Framework, Dapper, or Mediator)

The architecture therefore needed:

- Explicit SQL
- Parameterized commands
- Clear connection and transaction ownership
- Repository abstractions
- A reusable `DbDataSource`

---

## 3. Solution Map

```text
GarageLog.AppHost
 ├── GarageLog.Identity.Api
 ├── GarageLog.Api
 ├── SQL Server connection
 └── Angular application

GarageLog.ServiceDefaults
 └── Shared health, error, and web-host behavior

GarageLog.Identity.Api / GarageLog.Api
 └── Controllers and composition roots

GarageLog.Infrastructure
 └── ADO.NET, SQL repositories, JWT, BCrypt, initialization

GarageLog.Application
 └── Requests, handlers, validators, dispatcher

GarageLog.Domain
 └── Entities, rules, exceptions, repository contracts
```

Dependency direction:

```text
Domain
  ↑
Application
  ↑
Infrastructure
  ↑
API hosts
  ↑
Aspire AppHost
```

The core domain does not depend on databases, HTTP, Angular, or Aspire.

---

## 4. Why .NET Aspire?

Aspire is the local distributed-application composition layer.

It gives the project one place to:

- Start both APIs and the Angular development server
- Provide the shared database connection
- Coordinate service references
- Expose health information
- Make local service discovery and orchestration visible

## 5. Clean Architecture

Clean Architecture protects the business core from delivery and infrastructure
details.

### Domain

- `User`
- `Vehicle`
- `MaintenanceRecord`
- `MaintenanceCategory`
- `DomainException`
- Repository contracts

### Application

- Use-case requests and responses
- Handlers
- FluentValidation validators
- Custom request dispatcher

### Infrastructure

- SQL Server and ADO.NET
- `DbDataSource`
- Repositories
- BCrypt password hashing
- JWT generation and validation configuration
- Database schema initialization and development seed data

### API hosts

- HTTP contracts
- MVC controllers
- Authentication and authorization pipeline
- Dependency injection composition

Each layer has one reason to change.

---

## 6. Why CQRS Principles?

The application uses a lightweight CQRS style:

```text
Request
  ↓
IRequestDispatcher
  ↓
IRequestHandler<TRequest, TResponse>
  ↓
Repository / domain behavior
```

Examples:

- `GetAllVehiclesRequest`
- `CreateVehicleRequest`
- `GetMaintenanceRecordsRequest`
- `CreateMaintenanceRecordRequest`
- `LoginRequest`
- `CreateUserRequest`

CQRS is useful here because each operation has:

- A named input contract
- A dedicated handler
- A focused validation boundary
- A clear response type

The dispatcher also centralizes FluentValidation before handler execution.
This keeps controllers thin and makes use cases easy to test without HTTP.

This is intentionally a small custom dispatcher rather than a large framework:
the mechanism is visible, easy to evaluate, and sufficient for the project.

---

## 7. Identity and Common API Separation

The Identity API owns authentication concerns:

```text
POST /api/identity/register
POST /api/identity/login
```

The common Garage API owns protected business concerns:

```text
GET    /api/vehicles
POST   /api/vehicles
PUT    /api/vehicles/{id}
DELETE /api/vehicles/{id}

GET  /api/vehicles/{vehicleId}/maintenance-records
POST /api/vehicles/{vehicleId}/maintenance-records
```

The Identity API issues a JWT containing the user identity. The Garage API
validates the same signing key, issuer, audience, and lifetime rules.

---

## 8. Security and Data Isolation

Security is enforced at multiple boundaries:

### Passwords

- Passwords are never stored as plaintext.
- BCrypt hashes are generated in Infrastructure.

### Tokens

- Identity API generates JWT access tokens.
- Garage API validates signature, issuer, audience, and lifetime.

### Ownership

The authenticated user ID is extracted from the JWT and passed into
owner-aware application requests.

The application does not accept an owner ID from the browser. It derives
ownership from the authenticated request.

An inaccessible vehicle returns `404` to avoid revealing whether another
user's vehicle exists.

---

## 9. Why ADO.NET and `DbDataSource`?

ADO.NET was used to avoid Entity Framework, Dapper, or Mediator

`DbDataSource` provides a reusable database access boundary:

```text
Configuration
  ↓
SqlDataSourceFactory
  ↓
Singleton DbDataSource
  ↓
Repository connection
  ↓
Parameterized DbCommand
```

Benefits:

- Explicit SQL is easy to inspect and optimize.
- Parameters protect against SQL injection.
- SQL Server-specific behavior remains in Infrastructure.
- Repositories can be tested independently of controllers.
- Connection creation is centralized rather than repeated in every use case.

The Domain and Application layers know only repository interfaces. They do not
know that SQL Server or `Microsoft.Data.SqlClient` is being used.

---

## 10. Database Initialization

Development startup creates and seeds the schema through an ADO.NET initializer.

The initializer:

- Creates `Users`, `Vehicles`, and `MaintenanceRecords`
- Adds keys, foreign keys, checks, and indexes
- Seeds a local demo account and records
- Uses parameterized commands
- Is idempotent
- Uses a database application lock when both APIs start together

This is a local development convenience that keeps Aspire startup predictable.
The schema rules still live in SQL and are visible to evaluators.

---

## 11. Angular Responsibilities

The Angular application is a thin authenticated client of the APIs.

### Authentication

- Login and signup pages
- Session token storage
- Authorization interceptor
- Redirect on expired sessions

### Vehicle experience

- Vehicle list and CRUD forms
- Maintenance action on each vehicle card
- Maintenance dialog with table and create form

### Shared HTTP behavior

- Global non-2xx interceptor
- Backend `{ "message": "..." }` extraction
- Generic fallback message
- Snackbar display and auto-dismiss

Angular does not duplicate server ownership rules. It presents server results
and sends the authenticated token through the shared HTTP pipeline.

---

## 12. Error Handling

The shared ServiceDefaults layer handles domain failures consistently across
both APIs.

```json
{
  "message": "Vehicle mileage cannot decrease."
}
```

The response uses HTTP 500 for the current domain-exception contract.

The Angular HTTP interceptor:

1. Detects any non-2xx `HttpErrorResponse`.
2. Uses the backend message when available.
3. Shows a generic snackbar message otherwise.
4. Re-throws the error so the calling page can still update its local state.

This gives users immediate feedback without hiding errors from feature code.

---

## 13. Development Method

The project was built in dependency order:

```text
Foundation
  → Domain
  → Application
  → Infrastructure
  → API hosts
  → Aspire orchestration
  → Angular shell
  → Authentication
  → Database initialization
  → Vehicle workflows
  → Maintenance workflows
  → Frontend integration
```

