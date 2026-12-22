<div align="center">

<img src="https://raw.githubusercontent.com/Saatake/PsnClient/main/assets/icon.png" alt="PsnClient" width="84" />

# 🎮 PsnClient

**A modern, async, layered .NET 8+ client library for the PlayStation Network (PSN) API.**

[![CI](https://github.com/Saatake/PsnClient/actions/workflows/ci.yml/badge.svg)](https://github.com/Saatake/PsnClient/actions/workflows/ci.yml)
[![.NET 8+](https://img.shields.io/badge/.NET-8.0%2B-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C# 12](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Playground%20API-512BD4?logo=dotnet&logoColor=white)](src/PsnClient.PlaygroundApi)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?logo=swagger&logoColor=black)](src/PsnClient.PlaygroundApi)
[![xUnit](https://img.shields.io/badge/Tests-xUnit%20(57%20passing)-20B2AA)](tests/PsnClient.Tests)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

*Clean abstractions, `IHttpClientFactory` integration, OAuth 2.0 (NPSSO & refresh tokens), automatic ISO-8601 playtime parsing, and merged per-game trophy metadata.*

</div>

---

## 🛠️ Tech Stack

| Layer | Technologies |
| --- | --- |
| **Core Library (`PsnClient`)** | C# 12, .NET 8 (`net8.0`), `System.Text.Json`, `Microsoft.Extensions.Http` (`IHttpClientFactory`), `Microsoft.Extensions.Options`, NuGet (`snupkg` symbols + XML docs) |
| **Playground API (`PsnClient.PlaygroundApi`)** | ASP.NET Core Web API, `Swashbuckle.AspNetCore` (Swagger / OpenAPI with Bearer JWT auth) |
| **Testing (`PsnClient.Tests`)** | xUnit, `Microsoft.NET.Test.Sdk`, `coverlet.collector`, mocked `HttpMessageHandler` |
| **CI/CD** | GitHub Actions (`dotnet restore`, `build`, `test` on `ubuntu-latest`) |

---

## ✨ Features

- **🔐 NPSSO & OAuth 2.0 Flow (`IPsnAuthService`):** Exchange a 64-character `npsso` session cookie for OAuth `access_token` (~1h) and `refresh_token` (~60 days), or refresh expired tokens without re-authenticating.
- **🕹️ Played Games & Playtime (`IPsnGameService`):** Query single pages or paginate entire libraries (`GetAllPlayedGamesAsync`) from Sony's `gamelist/v2` endpoint, automatically converting ISO-8601 durations (e.g., `PT145H30M12S`) into `TimeSpan PlayDuration` and `double TotalHoursPlayed`.
- **🏆 Trophies & Platinums (`IPsnTrophyService`):**
  - Account-level trophy summary (`GetTrophySummaryAsync` — level, progress, bronze/silver/gold/platinum totals).
  - Paginated or full trophy title lists (`GetTrophyTitlesAsync`, `GetAllTrophyTitlesAsync`).
  - Platinum-only filter (`GetPlatinumTitlesAsync`).
  - Per-game trophy breakdown (`GetGameTrophiesAsync`) that automatically fetches and merges trophy definitions with the player's earned status, timestamps, and global rarity (`EarnedRatePercent`), with optional filtering by `trophyType` and `earned`.
- **👤 User Profiles (`IPsnProfileService`):** Retrieve Online ID, avatars, PlayStation Plus status, and languages — automatically resolving `"me"` to the numeric `accountId`.
- **⚠️ Typed Exceptions (`PsnApiException`, `PsnAuthenticationException`):** Structured error handling exposing HTTP status codes, raw response bodies, and parsed Sony/OAuth error codes.
- **💉 First-Class DI (`AddPsnClient()`):** Registers typed `HttpClient` instances (with `AllowAutoRedirect = false` and `UseCookies = false` isolated on the OAuth client) and `IOptions<PsnClientOptions>`.

---

## 🏗️ Architecture & Solution Layout

Calls flow strictly through interface abstractions so the library can be consumed directly in any .NET 8, 9, or 10 application (Web APIs, Workers, Console apps, etc.) and easily mocked in unit tests:

```text
Caller / Controller  ──▶  Abstractions (IPsnClient, IPsn*Service)
                                  │
                                  ▼
                             Services (Typed HttpClient implementations)
                                  │
                                  ▼
                            Models / DTOs  ◀──▶  PlayStation Network API
```

<details>
<summary><strong>📁 Repository Structure</strong></summary>

```text
PsnClient/
├── .github/workflows/ci.yml          # GitHub Actions build & test workflow
├── PsnClient.sln
├── src/
│   ├── PsnClient/                    # Packable NuGet Class Library (net8.0)
│   │   ├── Abstractions/             # IPsnClient, IPsnAuthService, IPsnGameService, IPsnTrophyService, IPsnProfileService
│   │   ├── Services/                 # PsnClient, PsnAuthService, PsnGameService, PsnTrophyService, PsnProfileService
│   │   ├── Models/                   # Auth, Games, Trophies, and Profile DTOs
│   │   ├── Exceptions/               # PsnApiException, PsnAuthenticationException
│   │   ├── Internal/                 # Endpoints, ISO-8601 duration parser, HTTP/pagination helpers
│   │   └── DependencyInjection/      # services.AddPsnClient()
│   └── PsnClient.PlaygroundApi/      # Local ASP.NET Core Web API + Swagger UI for live testing (not packed)
└── tests/
    └── PsnClient.Tests/              # xUnit test suite using mocked HttpMessageHandler (not packed)
```

</details>

---

## 🔑 How to Obtain Your `npsso` Cookie

1. Sign in to your PlayStation account in your browser at <https://www.playstation.com/>.
2. In the **same browser session**, open <https://ca.account.sony.com/api/v1/ssocookie>.
3. Copy the 64-character `"npsso"` value from the JSON response:
   ```json
   { "npsso": "YOUR_64_CHARACTER_NPSSO_TOKEN" }
   ```

> [!WARNING]
> **Token Lifetimes & Security**
> - `access_token`: valid for **~1 hour**.
> - `refresh_token`: valid for **~60 days** (use `RefreshAccessTokenAsync` to mint new access tokens without asking for a new `npsso`).
> - `npsso` cookie: typically valid for **~2 months** unless invalidated by logout or password change.
> - **Never commit** `npsso`, `access_token`, or `refresh_token` values to source control. Store them in environment variables, User Secrets, or encrypted database storage.

---

## 📦 Installation

```bash
dotnet add package PsnClient
```

Or via Package Manager Console:

```powershell
Install-Package PsnClient
```

---

## 🚀 Quick Start & Usage Examples

### 1. Register in Dependency Injection

```csharp
using PsnClient.DependencyInjection;

builder.Services.AddPsnClient(options =>
{
    options.AcceptLanguage = "pt-BR"; // Optional localized game titles & covers (default: "en-US")
    options.Timeout = TimeSpan.FromSeconds(30);
});
```

### 2. Authenticate and Refresh Tokens

```csharp
using PsnClient.Abstractions;

// Initial exchange using NPSSO
var tokens = await psnClient.Auth.AuthenticateWithNpssoAsync(npsso, cancellationToken);

// Later, when tokens.IsExpired is true, renew using refresh_token
if (tokens.IsExpired)
{
    tokens = await psnClient.Auth.RefreshAccessTokenAsync(tokens.RefreshToken, cancellationToken);
}
```

### 3. Fetch Played Games & Playtime

```csharp
using PsnClient.Models.Games;

var games = await psnClient.Games.GetAllPlayedGamesAsync(
    tokens.AccessToken,
    accountId: "me",
    categories: [PsnGameCategories.Ps4Game, PsnGameCategories.Ps5NativeGame],
    cancellationToken: cancellationToken);

foreach (var game in games)
{
    Console.WriteLine($"{game.DisplayName} | {game.TotalHoursPlayed}h ({game.PlayDuration}) | {game.PlayCount} launches");
}
```

### 4. Fetch Profile, Trophy Summary, Platinums & Per-Game Trophies

```csharp
using PsnClient.Models.Trophies;

// User profile (automatically resolves "me" to the numeric accountId)
var profile = await psnClient.Profile.GetProfileAsync(tokens.AccessToken, "me", cancellationToken);

// Overall account trophy summary
var summary = await psnClient.Trophies.GetTrophySummaryAsync(tokens.AccessToken, "me", cancellationToken);

// Only games where you earned the Platinum trophy
var platinums = await psnClient.Trophies.GetPlatinumTitlesAsync(tokens.AccessToken, "me", cancellationToken: cancellationToken);

// Per-game trophies (merges title metadata + player earned status + global rarity)
// Tip: Use npServiceName: "trophy2" for PS5/PC games, or "trophy" for PS3/PS4/Vita games
var missingGoldTrophies = await psnClient.Trophies.GetGameTrophiesAsync(
    tokens.AccessToken,
    npCommunicationId: "NPWR20188_00",
    npServiceName: "trophy2",
    trophyType: PsnTrophyTypes.Gold,
    earned: false,
    cancellationToken: cancellationToken);
```

### 5. Error Handling

```csharp
using PsnClient.Exceptions;

try
{
    var games = await psnClient.Games.GetPlayedGamesAsync(accessToken);
}
catch (PsnAuthenticationException ex)
{
    // Expired/invalid NPSSO, failed OAuth exchange, or HTTP 401 bearer token
    Console.WriteLine($"Auth error ({ex.StatusCode}, {ex.ErrorCode}): {ex.Message}");
}
catch (PsnApiException ex)
{
    // Other PSN API errors (e.g., 403 privacy restriction, 404 not found, 429 rate limit)
    Console.WriteLine($"PSN API error ({ex.StatusCode}, {ex.ErrorCode}): {ex.Message}");
}
```

---

## 📖 API Reference

`IPsnClient` exposes all four sub-services (`Auth`, `Games`, `Trophies`, `Profile`), which can also be injected individually:

<details>
<summary><strong>Service Interfaces & Methods</strong></summary>

### `IPsnAuthService`

| Method | Description |
| --- | --- |
| `ExchangeNpssoForAccessCodeAsync(npsso, ct)` | Exchanges an `npsso` cookie for a short-lived OAuth authorization code. |
| `ExchangeAccessCodeForTokensAsync(accessCode, ct)` | Exchanges an OAuth authorization code for `PsnAuthTokens`. |
| `AuthenticateWithNpssoAsync(npsso, ct)` | Runs both steps above in one call and returns `PsnAuthTokens`. |
| `RefreshAccessTokenAsync(refreshToken, ct)` | Mints a fresh `PsnAuthTokens` bundle from a stored `refresh_token`. |

### `IPsnGameService`

| Method | Description |
| --- | --- |
| `GetPlayedGamesAsync(token, accountId, limit, offset, categories, ct)` | Returns a single `PlayedGamesResponse` page (max `limit`: 300). |
| `GetAllPlayedGamesAsync(token, accountId, categories, pageSize, ct)` | Automatically paginates `nextOffset` and returns all `PlayedGameTitle` items. |

### `IPsnTrophyService`

| Method | Description |
| --- | --- |
| `GetTrophySummaryAsync(token, accountId, ct)` | Returns account `UserTrophySummary` (level, points, earned trophy counts). |
| `GetTrophyTitlesAsync(token, accountId, limit, offset, ct)` | Returns a single `TrophyTitlesResponse` page (max `limit`: 800). |
| `GetAllTrophyTitlesAsync(token, accountId, pageSize, ct)` | Automatically paginates and returns all `TrophyTitle` entries. |
| `GetPlatinumTitlesAsync(token, accountId, pageSize, ct)` | Returns all `TrophyTitle` entries where `EarnedTrophies.Platinum > 0`. |
| `GetGameTrophiesAsync(token, npCommunicationId, npServiceName, accountId, trophyGroupId, trophyType, earned, ct)` | Fetches and merges all definitions and player earned statuses into `GameTrophy` entries sorted by `TrophyId`. |

### `IPsnProfileService`

| Method | Description |
| --- | --- |
| `GetProfileAsync(token, accountId, ct)` | Returns `UserProfile` (`OnlineId`, avatars, PS Plus status). Resolves `"me"` via `trophySummary` automatically. |

</details>

---

## 🧪 Local Playground API (Swagger & Bruno)

The repository includes `PsnClient.PlaygroundApi` so you can inspect real PSN responses locally using **Swagger UI**, **Bruno**, **Postman**, or `curl`.

```bash
dotnet run --project src/PsnClient.PlaygroundApi
```

Open Swagger UI at `http://localhost:5090/swagger`:

1. Call **`POST /api/auth/npsso`** with `{ "npsso": "YOUR_NPSSO" }` and copy the returned `access_token`.
2. Click **`Authorize`** at the top-right of Swagger UI and paste **only the `access_token`** (do **not** type `Bearer ` — Swagger adds the prefix automatically).
3. Test any endpoint below:

| Method | Route | Notes |
| --- | --- | --- |
| `POST` | `/api/auth/npsso` | Body: `{ "npsso": "..." }` |
| `POST` | `/api/auth/refresh` | Body: `{ "refreshToken": "..." }` |
| `GET` | `/api/games` | Query: `accountId`, `limit`, `offset`, `categories`, `fetchAll` |
| `GET` | `/api/profile` | Query: `accountId` (defaults to `me`) |
| `GET` | `/api/trophies/summary` | Query: `accountId` (defaults to `me`) |
| `GET` | `/api/trophies/titles` | Query: `accountId`, `limit`, `offset`, `fetchAll` |
| `GET` | `/api/trophies/platinums` | Query: `accountId` (defaults to `me`) |
| `GET` | `/api/trophies/titles/{npCommunicationId}/trophies` | Query: `npServiceName` (`trophy` for PS3/PS4/Vita, `trophy2` for PS5), `accountId`, `trophyGroupId`, `trophyType`, `earned` |

> [!TIP]
> Find a game's `npCommunicationId` and `npServiceName` in the response of `GET /api/trophies/titles`.

---

## 📦 Build, Test & NuGet Publishing

```bash
# Build all projects in Release mode
dotnet build PsnClient.sln --configuration Release

# Run the unit test suite (xUnit with mocked HTTP responses)
dotnet test PsnClient.sln --configuration Release --verbosity normal

# Create NuGet package (.nupkg + .snupkg) in ./artifacts
dotnet pack src/PsnClient/PsnClient.csproj --configuration Release --output ./artifacts

# Publish to NuGet.org
dotnet nuget push ./artifacts/PsnClient.0.1.0.nupkg --api-key YOUR_NUGET_API_KEY --source https://api.nuget.org/v3/index.json
```

---

## ⚖️ Disclaimer

Sony does not offer an official public PlayStation Network API for consumer accounts. `PsnClient` interacts with Sony's internal web/mobile endpoints using user-supplied `npsso` session tokens and reverse-engineered schemas; changes by Sony may require updates to endpoints or OAuth parameters. Avoid excessive request bursts to respect Sony's rate limits.

## 📄 License

Licensed under the [MIT License](LICENSE).
