# ghlearning-lifetimes

[![.NET](https://github.com/gordon-hung/ghlearning-lifetimes/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-lifetimes/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-lifetimes/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-lifetimes)

**English** | [繁體中文](README.zh-TW.md)

A Web API that makes the three **dependency injection service lifetimes** of ASP.NET Core visible. Each service gets a random `lifetimeId` (`Guid`) when the container creates it, and `TodolistController` logs the IDs on every request, so you can see which instances are reused and which are new.

## Service lifetimes

| Lifetime | Service | Registered in | Behaviour you will see in the log |
|---|---|---|---|
| `AddSingleton` | `ISequentialGuidGenerator` | `GHLearning.Lifetimes.Core` | Same ID for every request for the lifetime of the app |
| `AddScoped` | `ITodolistService` | `GHLearning.Lifetimes.Services` | New ID per request, shared within that request |
| `AddTransient` | `ITodolistRepository` | `GHLearning.Lifetimes.Repositories` | New ID every time it is resolved - the controller's instance and the one injected into `TodolistService` differ |

```csharp
services.AddScoped<ITodolistService>(sp =>
    ActivatorUtilities.CreateInstance<TodolistService>(sp, Guid.NewGuid()));
```

The repository uses `AddDbContextFactory<SampleContext>` with MySQL (`Microting.EntityFrameworkCore.MySql`), so a transient repository can create its own `DbContext`.

## Project structure

| Project | Responsibility |
|---|---|
| `GHLearning.Lifetimes.Core` | Interfaces, models, `SequentialGuidGenerator` |
| `GHLearning.Lifetimes.Services` | `TodolistService` |
| `GHLearning.Lifetimes.Repositories` | `TodolistRepository`, EF Core `SampleContext` |
| `GHLearning.Lifetimes.Migrations` | EF Core migrations (`InitialCreate`) |
| `GHLearning.Lifetimes.ApiService` | `TodolistController`, `Program.cs` |
| `test/*` | Integration, migration, repository and service tests |

## Endpoints

Routes are lowercase (`LowercaseUrls = true`).

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/todolist` | List todos |
| `POST` | `/api/todolist` | Add a todo |
| `PATCH` | `/api/todolist/{id}/completed` | Mark a todo completed |
| `DELETE` | `/api/todolist/{id}` | Delete a todo |

Scalar UI: `/scalar/v1`.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and MySQL (connection string in `appsettings.json`).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.Lifetimes.ApiService
```

No MySQL server is needed: the tests use the EF Core in-memory provider and substitutes.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
