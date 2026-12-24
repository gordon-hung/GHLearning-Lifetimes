# ghlearning-lifetimes-sample

[![.NET](https://github.com/gordon-hung/ghlearning-lifetimes-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-lifetimes-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-lifetimes-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-lifetimes-sample)

[English](README.md) | **繁體中文**

讓 ASP.NET Core 三種 **相依性注入服務生命週期** 一目了然的 Web API。容器建立每個服務時會給它一個隨機的 `lifetimeId`（`Guid`），`TodolistController` 在每次請求時記錄這些 ID，讓您看到哪些執行個體被重複使用、哪些是新建的。

## 服務生命週期

| 生命週期 | 服務 | 註冊位置 | 在記錄中會看到的行為 |
|---|---|---|---|
| `AddSingleton` | `ISequentialGuidGenerator` | `GHLearning.LifetimesSample.Core` | 應用程式存活期間，每個請求的 ID 都相同 |
| `AddScoped` | `ITodolistService` | `GHLearning.LifetimesSample.Services` | 每個請求一個新 ID，同一請求內共用 |
| `AddTransient` | `ITodolistRepository` | `GHLearning.LifetimesSample.Repositories` | 每次解析都是新 ID：controller 取得的執行個體與注入 `TodolistService` 的不同 |

```csharp
services.AddScoped<ITodolistService>(sp =>
    ActivatorUtilities.CreateInstance<TodolistService>(sp, Guid.NewGuid()));
```

Repository 使用 `AddDbContextFactory<SampleContext>` 搭配 MySQL（`Microting.EntityFrameworkCore.MySql`），讓 transient 的 repository 可以自行建立 `DbContext`。

## 專案結構

| 專案 | 職責 |
|---|---|
| `GHLearning.LifetimesSample.Core` | 介面、模型、`SequentialGuidGenerator` |
| `GHLearning.LifetimesSample.Services` | `TodolistService` |
| `GHLearning.LifetimesSample.Repositories` | `TodolistRepository`、EF Core `SampleContext` |
| `GHLearning.LifetimesSample.Migrations` | EF Core migrations（`InitialCreate`） |
| `GHLearning.LifetimesSample.ApiService` | `TodolistController`、`Program.cs` |
| `test/*` | 整合、migration、repository 與服務測試 |

## 端點

路由為小寫（`LowercaseUrls = true`）。

| 方法 | 路徑 | 說明 |
|---|---|---|
| `GET` | `/api/todolist` | 列出待辦事項 |
| `POST` | `/api/todolist` | 新增待辦事項 |
| `PATCH` | `/api/todolist/{id}/completed` | 將待辦事項標記為完成 |
| `DELETE` | `/api/todolist/{id}` | 刪除待辦事項 |

Scalar UI：`/scalar/v1`。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 MySQL（連線字串見 `appsettings.json`）。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.LifetimesSample.ApiService
```

不需要 MySQL 伺服器：測試使用 EF Core in-memory provider 與替身。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
