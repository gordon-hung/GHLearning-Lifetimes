# ghlearning-lifetimes-sample

[![.NET](https://github.com/gordon-hung/ghlearning-lifetimes-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-lifetimes-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-lifetimes-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-lifetimes-sample)

**English** | [繁體中文](README.zh-TW.md)

A Web API that makes the three **dependency injection service lifetimes** of ASP.NET Core visible. Each service gets a random `lifetimeId` (`Guid`) when the container creates it, and `TodolistController` logs the IDs on every request, so you can see which instances are reused and which are new.

## Service lifetimes

| Lifetime | Service | Registered in | Behaviour you will see in the log |
|---|---|---|---|
| `AddSingleton` | `ISequentialGuidGenerator` | `GHLearning.LifetimesSample.Core` | Same ID for every request for the lifetime of the app |
| `AddScoped` | `ITodolistService` | `GHLearning.LifetimesSample.Services` | New ID per request, shared within that request |
| `AddTransient` | `ITodolistRepository` | `GHLearning.LifetimesSample.Repositories` | New ID every time it is resolved - the controller's instance and the one injected into `TodolistService` differ |

```csharp
services.AddScoped<ITodolistService>(sp =>
    ActivatorUtilities.CreateInstance<TodolistService>(sp, Guid.NewGuid()));
```

The repository uses `AddDbContextFactory<SampleContext>` with MySQL (`Microting.EntityFrameworkCore.MySql`), so a transient repository can create its own `DbContext`.

## Project structure

| Project | Responsibility |
|---|---|
| `GHLearning.LifetimesSample.Core` | Interfaces, models, `SequentialGuidGenerator` |
| `GHLearning.LifetimesSample.Services` | `TodolistService` |
| `GHLearning.LifetimesSample.Repositories` | `TodolistRepository`, EF Core `SampleContext` |
| `GHLearning.LifetimesSample.Migrations` | EF Core migrations (`InitialCreate`) |
| `GHLearning.LifetimesSample.ApiService` | `TodolistController`, `Program.cs` |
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
dotnet run --project src/GHLearning.LifetimesSample.ApiService
```

No MySQL server is needed: the tests use the EF Core in-memory provider and substitutes.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
