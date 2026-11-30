# INPUT
Create an implementation plan for a RESTful task management API using ASP.NET Core Web API and Dapper.

The API should support creating, listing, retrieving, updating, and deleting tasks. Each task should have:

Id: Guid
Title: string
Description: string
Status: int
DueDate: DateTime
UserId: Guid, referencing an existing user

Please include:

A task model, DTOs, and basic input validation.
Database connection setup and SQL scripts for the tasks table.
Dapper queries for each CRUD operation, using parameters.
RESTful endpoints with appropriate HTTP status codes.
Clear handling for missing tasks and invalid input.
Example requests and instructions for running the project.
Keep the structure simple and maintainable. State your assumptions about the database, status values, authentication, and how tasks are associated with users.
Use .net 10, apply best practices and conventions. 

# OUTPUT

# Implementation plan: task management API

## Goal and assumptions

Build a new, standalone ASP.NET Core Web API targeting .NET 10, with SQL Server and parameterized Dapper data access. Tasks are private to the authenticated user. Public registration and login are in scope; an ASP.NET Core Identity custom Dapper user store is required instead of EF Core.

- Use Identity's first-party opaque bearer tokens, not JWTs or an OAuth/OIDC server. Its built-in login also issues refresh tokens; this is explicitly accepted. Document that these tokens are intended for first-party scenarios and are not an interoperable identity-provider solution.
- Expose registration, login and refresh only. Account management, email confirmation, password reset, two-factor authentication, roles, user deletion, and administrative features are outside this initial scope. Document these limitations and the production implications of public registration without email verification.
- Status values are `0 = Todo`, `1 = InProgress`, and `2 = Done`; reject all other values.
- A task belongs to the authenticated user's persisted GUID. Clients never set or change `UserId`. Every task query filters by that GUID, including writes.
- `DueDate` is required, is an instant in UTC, and must be sent with an explicit UTC designator (`Z` or `+00:00`). Past dates are permitted.
- SQL Server holds both the Identity users and tasks. A script creates the necessary user table for new installations; the account is created through registration, not a hard-coded seed. Existing databases require an explicitly reviewed migration rather than running the fresh-install script blindly.

## Planned structure

- `TaskManagement.Api`: controllers for tasks, DTOs and validation; a task model and status enum; Dapper connection factory and task repository; custom Dapper Identity user store; configuration and middleware.
- `sql/001-create-schema.sql`: fresh SQL Server schema, including the user table, task table, foreign key and indexes.
- `TaskManagement.Api.Tests`: focused API and SQL Server integration tests.
- `README.md` and an HTTP request examples file: prerequisites, database creation, configuration, register/login/refresh and CRUD examples.

Keep the number of layers small: controllers handle HTTP, DTOs define input/output, and repositories own SQL. Use ASP.NET Core Identity's `UserManager`/`SignInManager` and password hashing and validation rather than inventing password cryptography.

## Implementation steps

1. **Scaffold and configure.** Create the .NET 10 Web API and test project; add Dapper, Microsoft.Data.SqlClient, ASP.NET Core Identity and appropriate test dependencies. Register controllers, validation, Problem Details, the SQL connection factory, the user store, Identity bearer authentication and authorization. Use development user secrets/environment variables for the connection string; fail clearly if required configuration is missing. Require HTTPS outside local development, avoid logging credentials or bearer tokens, and configure rate limiting for public authentication endpoints.

2. **Create the SQL schema.** Define `Users` with GUID primary key, normalized unique email/user name, Identity password hash, security stamp, concurrency stamp, and fields needed for lockout and the selected Identity store interfaces. Define `Tasks` with `Id uniqueidentifier` primary key, required `Title nvarchar(200)`, required `Description nvarchar(4000)`, `Status int` with a check constraint for 0–2, `DueDate datetime2(7)` representing UTC, and `UserId uniqueidentifier` referencing `Users(Id)`. Add an index beginning with `UserId`, supporting stable list ordering. Use explicit constraints, preserve users and tasks on foreign-key conflicts, and do not interpolate values into SQL.

3. **Implement Identity and authentication.** Implement and register the custom Identity store interfaces actually needed by the supported framework endpoints, including user, email, password, security-stamp and lockout support. Persist and normalize identity data, enforce normalized uniqueness in SQL, handle concurrency conflicts and duplicate-registration races, and test the store's contract. Configure password policy and lockout; use generic login failure responses. Use the supported Identity bearer handlers and endpoint behavior for registration, login and refresh. If using `MapIdentityApi`, add a fail-closed route allowlist before its endpoint execution so *only* the three agreed endpoints are reachable; test every other mapped endpoint returns 404, including alternate methods and path variations. Do not copy token cryptography or implement an ad hoc JWT issuer. Configure access and refresh token lifetimes, and persist and protect ASP.NET Core Data Protection keys across restarts and instances in production. Document that already-issued tokens remain valid until expiration unless explicit revocation is added; refresh tokens must be protected by the client.

4. **Implement task data and validation.** Define a task model with the requested types and separate create/update and response DTOs. Require nonblank title and description (maximum 200 and 4000 characters respectively), a present valid status, and a present explicitly UTC due date. Distinguish omitted fields from default values, including status `0`; reject empty GUID route values and malformed JSON consistently. Ensure UTC remains UTC on database reads despite SQL Server `datetime2` lacking a time-zone marker. Never include a client-controlled `UserId` in write DTOs.

5. **Implement the parameterized Dapper repository.** Open and dispose SQL connections per operation; pass cancellation tokens via `CommandDefinition`. Implement insert, list, get, update and delete with named parameters. Scope each operation by the authenticated user; for update/delete, use affected-row counts instead of a separate existence check. Generate task IDs on the server, return inserted/updated values as appropriate, and order lists deterministically by due date then ID. Let unexpected database errors surface through centralized logging and a non-sensitive server error response rather than reporting false success.

6. **Implement REST endpoints.** Require authentication for all task endpoints and derive the GUID from the validated Identity principal; reject a missing or invalid principal rather than accepting a user ID from input.

   | Method | Route | Success | Other expected responses |
   | --- | --- | --- | --- |
   | POST | `/api/tasks` | `201 Created`, response body and `Location` of the new resource | `400`, `401` |
   | GET | `/api/tasks` | `200 OK`, array of the current user's tasks, including an empty array | `401` |
   | GET | `/api/tasks/{id}` | `200 OK`, task body | `400` for malformed/empty ID, `401`, `404` |
   | PUT | `/api/tasks/{id}` | `200 OK`, updated task body; full replacement of writable fields | `400`, `401`, `404` |
   | DELETE | `/api/tasks/{id}` | `204 No Content` | `400`, `401`, `404` |

   A task owned by someone else is indistinguishable from a missing task (`404`). Use standard validation Problem Details for invalid input and a consistent `404` error representation. Use routing/validation that actually produces the documented `400` for malformed IDs rather than relying on a GUID route constraint that would return `404`.

7. **Document and verify.** Include exact SQL Server and .NET 10 prerequisites, `sqlcmd` schema application, connection-string secret setup, HTTPS startup, and example registration, login, refresh, authenticated create/list/get/update/delete requests. Show where the returned access and refresh tokens are used and avoid real secrets. Run targeted unit and integration tests plus the build. Integration tests use an isolated SQL Server test database and exercise real Dapper queries and schema.

## Verification cases

- Register and authenticate two users; verify password validation, duplicate normalized registration, lockout/rate limiting, invalid credentials, token expiry and refresh. Confirm all non-allowlisted Identity routes are unreachable.
- Create, list, retrieve, update and delete tasks; verify correct response codes, `Location`, response shape, list ordering and deletion.
- Confirm each CRUD operation is restricted to its owner, including a guessed ID, and a nonexistent ID returns the same `404`. Verify missing or invalid authentication returns `401`.
- Reject missing/blank/oversized fields, invalid and omitted status, missing/invalid/non-UTC dates, malformed IDs and malformed JSON; accept status `0` and UTC timestamps, and verify UTC round trips.
- Verify database foreign-key and status constraints, Dapper parameterization with special characters, concurrent duplicate registration and write/not-found behavior.


# Validated the AI's suggestions

| Topic | Suggestions presented | My choices |
|---|---|---|
| Database | SQL Server, PostgreSQL, or SQLite | **SQL Server** integrates well with .NET and supports Dapper and SQL scripts. |
| Users | Existing users table or minimal local table | **Include a users table** makes the standalone project runnable and supports the task foreign key. |
| Authentication | Caller supplies UserId or authenticated user determines it | **Authenticated ownership** prevents clients from assigning tasks to arbitrary users. |
| Status | Three defined values or any integer | **Todo, InProgress, Done** provides a clear, enforceable workflow. |
| Scope | New standalone project or existing project | **Standalone** fits because there is not existing project. |
| Identity | External provider or registration and login in the API | **In-API identity** makes the example self-contained, but adds security responsibilities. |
| Access | Own tasks only or all users’ tasks | **Own tasks only** protects user data. |
| Due dates | UTC only or any offset | **UTC** simplifies storage and comparisons. |
| Identity storage | Identity with EF Core or custom Dapper store | **Dapper store** keeps data access consistent with the requested technology, though it requires more implementation and testing. |
| Registration | Public or administrator-restricted | **Public registration** suits a self-service task app. |
| Tokens | Access only or access plus refresh | **access plus refreshy** to use Identity’s built-in bearer flow. |
| Token implementation | OpenIddict, external provider, or Identity opaque tokens | **Identity opaque tokens** suit a first-party API without a separate identity server. They are not JWTs or a general OAuth/OIDC solution. |
| Identity endpoints | Full built-in set or registration, login and refresh only | **Only those three** keeps the API focused; other built-in endpoints must be blocked. |
