# Multitool API

A RESTful Web API built with **.NET 10** and **ASP.NET Core**, serving as the backend for the [Multitool Frontend](https://github.com/fabian-kuehnlein/Multitool-Frontend.git).
The application follows a **Clean Architecture** pattern and currently provides the following features:
- **Authentication & Security** with JWT-based protection and rate limiting.
- **Calendar** with recurring event support.
- **Kanban** boards with columns, cards, categories and board members.
- **Custom Table Builder** for user-defined data structures.
- **Todo List** for task management.
- **Work Time Planner** for tracking work days, overtime and home office usage.

---

## Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [API Reference](#api-reference)
- [Environment Variables](#environment-variables)
- [Test coverage](#test-coverage)
- [CI/CD](#cicd)

---

## Features

### Calendar
- Create, read, update and delete calendar events
- Support for **recurring events** via iCalendar `RRULE` strings (daily, weekly, monthly, yearly)
- Date-range-based event retrieval with optional **category filtering**
- Full-text **event search** across title and notes
- **German public holidays** fetched from a third-party API ([api-feiertage.de](https://get.api-feiertage.de))
- Category management with custom colors

### Custom Table Builder
- Dynamically create tables with user-defined columns
- Five supported column types: `String`, `Int`, `Decimal`, `Date`, `Bool`
- Add, remove and reorder columns and rows at runtime
- Inline cell editing with automatic type coercion and validation
- Persistent row and column ordering

### Todo List
- Create, read, update, and delete task items
- Toggle task completion status
- Request validation for task creation and updates

### Kanban
- Create and manage boards with customizable columns
- Create, edit, delete and move cards between columns
- Assign categories to boards and cards
- Manage board members and board access

### Work Time Planner
- Create, read, update and delete individual **work days**, including start/end time, break minutes and home office flag
- Automatic calculation of **worked minutes** and **overtime minutes** based on the configured daily target and start/end time
- Day status support (`Normal`, `Holiday`, `Vacation`, `Sick`) — non-working statuses are excluded from time calculations
- **Locking** of work days to prevent further modification or deletion once finalized
- **Week summaries** per ISO year/week, accumulating overtime carried over from the previous week
- Configurable **work time settings**: daily target minutes, break rules (for >6h and >9h work days), and a monthly home office limit
- Endpoint to retrieve the number of **home office days** for a given month/year

### Authentication & Security
- **JWT-based authorization** protecting core API endpoints
- **Role-based access control** (`User`, `Admin`); administrative endpoints require the `Admin` role
- **Per-user data isolation** enforced centrally via EF Core global query filters
- **Rate limiting** configured on the login endpoint to prevent brute force attempts
- Secure password hashing using **BCrypt**
- Account **lockout** after repeated failed login attempts
- Deactivated accounts are rejected on login

### Background Jobs
- Scheduled database cleanup of past calendar events using a customizable cron expression
- Scheduled database cleanup of completed past todo items using a customizable cron expression

---

## Architecture

The solution follows a **Clean Architecture** approach with a strict separation of concerns across four layers:

```
┌─────────────────────────────────────────────┐
│               Multitool.Api                 │  Controllers, Exception Handling, DI Setup
├─────────────────────────────────────────────┤
│           Multitool.Application             │  Business Logic, Services, DTOs, Mappings
├─────────────────────────────────────────────┤
│             Multitool.Domain                │  Entities, Interfaces, Enums, Exceptions
├─────────────────────────────────────────────┤
│          Multitool.Infrastructure           │  EF Core, Repositories, External API Clients, Auth
└─────────────────────────────────────────────┘
```
---

## Tech Stack

| Category | Technology |
|---|---|
| Runtime | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core 10 |
| Database | PostgreSQL |
| Object Mapping | Mapster |
| Containerization | Docker |
| Testing | xUnit, Moq, FluentAssertions, Testcontainers.PostgreSql, Respawn |
| Documentation | Swagger / OpenAPI |
| CI/CD | GitHub Actions |
| Cryptography & Auth | BCrypt.Net-Next, JWT (JSON Web Tokens) |
| Scheduling | Cronos |

---

## Project Structure

The following project structure illustrates the Clean Architecture layout and the separation of concerns across API, Application, Domain, and Infrastructure layers.

```
Multitool.sln
│
├── src/
│   ├── Multitool.Api/                  # Entry point, controllers, middleware, background jobs
│   │   ├── Authentication/
│   │   ├── BackgroundJobs/
│   │   ├── Configuration/
│   │   ├── Controllers/
│   │   ├── Exceptions/
│   │   └── Extensions/
│   │
│   ├── Multitool.Application/          # Services, DTOs, mappings
│   │   ├── Extensions/
│   │   ├── Interfaces/
│   │   ├── Mappings/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Settings/
│   │
│   ├── Multitool.Domain/               # Core entities and contracts
│   │   ├── Contracts/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   └── Interfaces/
│   │
│   └── Multitool.Infrastructure/       # EF Core, repositories, API clients, authentication helpers
│       ├── ApiClients/
│       ├── Authentication/
│       ├── Data/
│       │   ├── Configurations/
│       │   ├── Conventions/
│       │   ├── Converters/
│       │   └── Migrations/
│       └── Repositories/
│
└── tests/
    ├── Multitool.Api.Tests/            # Controller tests
    │   └── Controllers/
    ├── Multitool.Application.Tests/    # Service tests
    ├── Multitool.Infrastructure.Tests/ # Repository and PostgreSQL integration tests
    │   ├── Fixtures/
    │   └── Repository/
    └── Multitool.Tests.Shared/         # Shared test data and fixtures
```

---

## API Reference

All endpoints are also available via Swagger UI at `/swagger` when running in development mode.

### Authentication – `/api/authentication`

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/login` | Authenticates a user and returns a JWT session token. Rate-limited by IP. |

### Account – `/api/account`

Self-service credential endpoints for the authenticated user.

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/credentials/verify` | Verifies the current username and password before a credential change. |
| `PUT` | `/credentials/setup` | Sets credentials during forced credential setup. |
| `PUT` | `/credentials` | Changes credentials using the current password. |

### Administration – `/api/admin`

All endpoints require the `Admin` role.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/users` | Get all users. |
| `POST` | `/users` | Create a new user with a temporary password and role. |
| `PUT` | `/users/{id}/password` | Set a new temporary password and clear an existing lockout. |
| `PUT` | `/users/{id}/active` | Activate or deactivate a user. |

### Calendar – `/api/calendar`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/events` | Get events by date range; optionally filter by category IDs. Requires JWT. |
| `GET` | `/events/search` | Full-text search across event title and note. Requires JWT. |
| `POST` | `/events` | Create a new calendar event. Requires JWT. |
| `PUT` | `/events/{id}` | Update an existing calendar event. Requires JWT. |
| `DELETE` | `/events/{id}` | Delete a calendar event by ID. Requires JWT. |
| `GET` | `/holidays/{year}` | Get Bavarian public holidays for a given year. |
| `POST` | `/events/ical` | Generate and download an iCalendar file for an event. Requires JWT. |

### Category – `/api/category`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/categories` | Get available categories. Requires JWT. |
| `POST` | `/categories` | Create a category. Requires JWT. |
| `PUT` | `/categories/{id}` | Update a category. Requires JWT. |
| `DELETE` | `/categories/{id}` | Delete a category. Requires JWT. |

### Kanban – `/api/kanban`

All endpoints require JWT authorization.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/boards` | Get the boards accessible to the current user. |
| `POST` | `/boards` | Create a board with default columns. |
| `GET` | `/boards/{boardId}` | Get board details. |
| `PUT` | `/boards/{boardId}` | Update board metadata. |
| `DELETE` | `/boards/{boardId}` | Delete a board. |
| `POST` | `/boards/{boardId}/columns` | Create a column. |
| `PUT` | `/columns/{columnId}` | Rename a column. |
| `PUT` | `/boards/{boardId}/columns/order` | Reorder board columns. |
| `DELETE` | `/columns/{columnId}` | Delete a column. |
| `POST` | `/boards/{boardId}/cards` | Create a card in a board. |
| `GET` | `/cards/{cardId}` | Get a card. |
| `PUT` | `/cards/{cardId}` | Update a card. |
| `DELETE` | `/cards/{cardId}` | Delete a card. |
| `PATCH` | `/cards/{cardId}/move` | Move a card to another column or position. |
| `PUT` | `/cards/{cardId}/categories` | Set categories on a card. |
| `PUT` | `/boards/{boardId}/categories` | Set categories available on a board. |
| `GET` | `/boards/{boardId}/members` | Get board members. |
| `POST` | `/boards/{boardId}/members` | Add a board member. |
| `DELETE` | `/boards/{boardId}/members/{userId}` | Remove a board member. |

### Custom Tables – `/api/table`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/tables` | Get a list of all tables. Requires JWT. |
| `GET` | `/tables/{id}` | Get a full table with columns and rows. Requires JWT. |
| `POST` | `/tables` | Create a new table with an initial column. Requires JWT. |
| `PUT` | `/tables/{id}` | Rename a table. Requires JWT. |
| `DELETE` | `/tables/{id}` | Delete a table and all its data. Requires JWT. |
| `POST` | `/tables/{tableId}/columns` | Add a new default column to a table. Requires JWT. |
| `PUT` | `/columns/{id}` | Update column name, type and order. Requires JWT. |
| `PUT` | `/columns/order` | Reorder multiple columns in bulk. Requires JWT. |
| `DELETE` | `/tables/{tableId}/columns/{columnId}` | Delete a column. Requires JWT. |
| `POST` | `/tables/{tableId}/rows` | Add a new empty row. Requires JWT. |
| `PUT` | `/rows/order` | Reorder multiple rows in bulk. Requires JWT. |
| `DELETE` | `/tables/{tableId}/rows` | Delete multiple rows by ID. Requires JWT. |
| `PUT` | `/rows/{rowId}/cells/{columnId}` | Create or update a single cell value. Requires JWT. |

### Todo List – `/api/todo`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/` | Get all todo items. Requires JWT. |
| `POST` | `/` | Create a new todo item. Requires JWT. |
| `PUT` | `/{id}` | Update an existing todo item's details. Requires JWT. |
| `PATCH` | `/{id}/done` | Set a todo item's completion status. Requires JWT. |
| `DELETE` | `/{id}` | Delete a todo item by ID. Requires JWT. |

### Work Time Planner – `/api/worktimeplanner`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/workdays` | Get work days within a date range (`startDate`, `endDate`). Requires JWT. |
| `PUT` | `/workdays` | Create or update a work day. Requires JWT. |
| `PUT` | `/workdays/{id}/lock` | Lock or unlock a work day. Requires JWT. |
| `DELETE` | `/workdays/{id}` | Delete a work day. Requires JWT. |
| `GET` | `/overtime-balance` | Get the current total overtime balance. Requires JWT. |
| `GET` | `/homeoffice` | Get home office days for a given `year` and `month`. Requires JWT. |

### Settings – `/api/settings`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/` | Get the current user's settings. Requires JWT. |
| `PATCH` | `/{module}/{key}` | Update a setting. Requires JWT. |

### Status – `/api/status`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/live` | Liveness check endpoint. Allows anonymous access. |

---

## Environment Variables

Configure the following environment variables or configuration keys in your `appsettings.json` / container environment:

| Variable | Description |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment, e.g. `Development` or `Production` |
| `ConnectionStrings__DefaultConnection` | Connection string to the PostgreSQL database |
| `CronJobs__CleanUpPastEvents` | Cron expression for background cleanup of calendar events |
| `CronJobs__CleanUpPastEventsMonths` | Months of past calendar events to retain during cleanup (default: `3`) |
| `CronJobs__CleanUpPastTodos` | Cron expression for background cleanup of completed past todo items |
| `CronJobs__CleanUpPastTodosDays` | Days of past todos to retain during cleanup (default: `14`) |
| `Jwt__Key` | Secret key used to sign JWT session tokens (required) |
| `Jwt__Issuer` | Issuer of the JWT session tokens (default: `MultitoolApi`) |
| `Jwt__Audience` | Audience of the JWT session tokens (default: `MultitoolFrontend`) |

---

## Test coverage

| Project | Scope |
|---|---|
| `Multitool.Api.Tests` | Controller tests — verifies HTTP responses, routing, and service delegation |
| `Multitool.Application.Tests` | Service tests — verifies business logic and repository interactions |
| `Multitool.Infrastructure.Tests` | Repository integration tests against PostgreSQL using `Testcontainers.PostgreSql`, plus infrastructure helper tests |
| `Multitool.Tests.Shared` | Shared test fixtures, mock setups, and test seed data |

Tests are written with **xUnit**, assertions use **FluentAssertions**, and dependencies are mocked with **Moq**. Repository integration tests start a PostgreSQL container with Testcontainers and use Respawn to reset the database between tests. Docker must be running to execute these tests; SQLite is not used for repository tests.

---

## CI/CD

A GitHub Actions workflow runs on every push and pull request to `main` and `dev`:

1. Restores NuGet dependencies
2. Builds the solution in Release configuration
3. Runs the API controller tests
4. Runs the application service tests
5. Runs the infrastructure repository tests
