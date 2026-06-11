# GameLibrary API

A RESTful API for managing a personal game library, built with ASP.NET Core 8.0 following Clean Architecture principles.

## Features

- User registration and login with JWT authentication
- Platform management (CRUD)
- Game management (CRUD) with platform associations
- Personal game library per user (add, list, remove)

## Tech Stack

- **ASP.NET Core 8.0**
- **Entity Framework Core** — SQL Server
- **ASP.NET Core Identity** — user management
- **JWT Bearer** — authentication
- **FluentValidation** — request validation
- **Swashbuckle** — Swagger UI

## Architecture

Clean Architecture with 4 layers:

- `GameLibrary.Domain` — Entities
- `GameLibrary.Application` — Interfaces, Services, DTOs, Validators
- `GameLibrary.Persistence` — EF Core, Repository, Migrations
- `GameLibraryProject` — ASP.NET Core Web API

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | /api/auth/register | Register |
| POST | /api/auth/login | Login |
| GET/POST/PUT/DELETE | /api/game | Game CRUD |
| POST | /api/game/{id}/platforms/{platformId} | Add platform to game |
| GET/POST/PUT/DELETE | /api/platform | Platform CRUD |
| GET | /api/usergame | Get my library |
| POST | /api/usergame/{gameId} | Add game to library |
| DELETE | /api/usergame/{gameId} | Remove game from library |

## Setup

1. Update connection string and JWT settings in `appsettings.json`
2. Apply migrations: `dotnet ef database update`
3. Run: `dotnet run`
4. Open Swagger: `https://localhost:{port}/swagger`
