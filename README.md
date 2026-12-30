# PsnClient

`PsnClient` is a .NET 8 C# client library for interacting with PlayStation Network (PSN) web and mobile APIs. Instead of dealing with raw HTTP calls, custom OAuth redirects, pagination loops, and ISO-8601 duration parsing by hand, you register `AddPsnClient()` and work with typed C# services and models.

[![NuGet](https://img.shields.io/nuget/v/PsnClient.svg)](https://www.nuget.org/packages/PsnClient)
[![CI](https://github.com/Saatake/PsnClient/actions/workflows/ci.yml/badge.svg)](https://github.com/Saatake/PsnClient/actions/workflows/ci.yml)
[![.NET 8+](https://img.shields.io/badge/.NET-8.0%2B-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## What it does

- **Authentication (`IPsnAuthService`):** Exchanges a PlayStation `npsso` session cookie for OAuth2 `access_token` and `refresh_token` values, and refreshes expired access tokens without re-supplying the cookie.
- **Played games and playtime (`IPsnGameService`):** Queries PS4, PS5, and PC played titles with automatic pagination and parses Sony's ISO-8601 `playDuration` strings (including durations over 24 hours such as `PT145H30M12S`) into `TimeSpan` and `TotalHoursPlayed`.
- **Trophies and platinums (`IPsnTrophyService`):** Retrieves account trophy summaries, full trophy title lists, platinum-only titles, and individual game trophies (merging title definitions with player earned status and global rarity, with optional grade and earned filters).
- **Profiles (`IPsnProfileService`):** Fetches profile details (`OnlineId`, avatars, PlayStation Plus status, languages) and resolves `"me"` automatically to the numeric `accountId`.

## Installation

```bash
dotnet add package PsnClient
```

Or in Visual Studio Package Manager Console:

```powershell
Install-Package PsnClient
```

## Getting an NPSSO token

1. Sign in at <https://www.playstation.com/> in your browser.
2. In the same browser session, open <https://ca.account.sony.com/api/v1/ssocookie>.
3. Copy the 64-character `npsso` value from the JSON response:

```json
{ "npsso": "YOUR_64_CHARACTER_NPSSO_TOKEN" }
```

Token lifetimes:
- `access_token`: ~1 hour
- `refresh_token`: ~60 days (use `RefreshAccessTokenAsync` to renew access tokens)
- `npsso`: ~2 months unless revoked by signing out or changing your password

Do not commit `npsso`, `access_token`, or `refresh_token` values to Git. Keep them in environment variables, User Secrets, or encrypted storage.

## Usage

### Register services

```csharp
using PsnClient.DependencyInjection;

builder.Services.AddPsnClient(options =>
{
    options.AcceptLanguage = "pt-BR"; // default: "en-US"
    options.Timeout = TimeSpan.FromSeconds(30);
});
```

`AddPsnClient` registers typed `HttpClient` instances via `IHttpClientFactory` (with `AllowAutoRedirect = false` and `UseCookies = false` on the OAuth client) along with `IPsnClient` and each individual service interface.

### Authenticate and refresh tokens

```csharp
var tokens = await psnClient.Auth.AuthenticateWithNpssoAsync(npsso, cancellationToken);

if (tokens.IsExpired)
{
    tokens = await psnClient.Auth.RefreshAccessTokenAsync(tokens.RefreshToken, cancellationToken);
}
```

### Automatic token refresh (`IPsnTokenManager`)

For long-lived apps, use `IPsnTokenManager` (backed by `InMemoryPsnTokenStore` by default, or register your own scoped `IPsnTokenStore` before `AddPsnClient()` to persist tokens in a database):

```csharp
// Once, when connecting the user's account:
await tokenManager.InitializeWithNpssoAsync(npsso, cancellationToken);

// On every subsequent call — automatically refreshes when expired (thread-safe):
var accessToken = await tokenManager.GetValidAccessTokenAsync(cancellationToken: cancellationToken);
var games = await psnClient.Games.GetAllPlayedGamesAsync(accessToken, cancellationToken: cancellationToken);
```

### Played games and playtime

```csharp
using PsnClient.Models.Games;

var games = await psnClient.Games.GetAllPlayedGamesAsync(
    tokens.AccessToken,
    accountId: "me",
    categories: [PsnGameCategories.Ps4Game, PsnGameCategories.Ps5NativeGame],
    cancellationToken: cancellationToken);

foreach (var game in games)
{
    Console.WriteLine($"{game.DisplayName} - {game.TotalHoursPlayed}h ({game.PlayDuration}), {game.PlayCount} launches");
}
```

Sony returns `playDuration` as ISO-8601 strings (for example `PT145H30M12S`). `PlayedGameTitle.PlayDuration` and `TotalHoursPlayed` handle durations above 24 hours without throwing.

### Profile, platinums, and per-game trophies

```csharp
using PsnClient.Models.Trophies;

// Resolves "me" to the numeric accountId via trophySummary before querying the profile endpoint.
var profile = await psnClient.Profile.GetProfileAsync(tokens.AccessToken, "me", cancellationToken);

var summary = await psnClient.Trophies.GetTrophySummaryAsync(tokens.AccessToken, "me", cancellationToken);

var platinums = await psnClient.Trophies.GetPlatinumTitlesAsync(tokens.AccessToken, "me", cancellationToken: cancellationToken);

// Merges title metadata with user earned status and global rarity.
// Pass npServiceName: "trophy2" for PS5/PC games, or "trophy" for PS3/PS4/Vita games.
var missingGolds = await psnClient.Trophies.GetGameTrophiesAsync(
    tokens.AccessToken,
    npCommunicationId: "NPWR20188_00",
    npServiceName: "trophy2",
    trophyType: PsnTrophyTypes.Gold,
    earned: false,
    cancellationToken: cancellationToken);
```

### Error handling

```csharp
using PsnClient.Exceptions;

try
{
    var games = await psnClient.Games.GetPlayedGamesAsync(accessToken);
}
catch (PsnAuthenticationException ex)
{
    // Invalid/expired NPSSO, OAuth exchange failure, or HTTP 401 bearer token.
    Console.WriteLine($"Auth error ({ex.StatusCode}, {ex.ErrorCode}): {ex.Message}");
}
catch (PsnApiException ex)
{
    // Other PSN API failures (403 privacy, 404 not found, 429 rate limit, etc.).
    Console.WriteLine($"API error ({ex.StatusCode}, {ex.ErrorCode}): {ex.Message}");
}
```

## Services

`IPsnClient` exposes `Auth`, `Games`, `Trophies`, and `Profile`. Each interface can also be injected directly.

| Interface | Method | Notes |
| --- | --- | --- |
| `IPsnAuthService` | `ExchangeNpssoForAccessCodeAsync(npsso, ct)` | Exchanges `npsso` for an OAuth authorization code. |
| `IPsnAuthService` | `ExchangeAccessCodeForTokensAsync(accessCode, ct)` | Exchanges an authorization code for `PsnAuthTokens`. |
| `IPsnAuthService` | `AuthenticateWithNpssoAsync(npsso, ct)` | Runs both steps above in one call. |
| `IPsnAuthService` | `RefreshAccessTokenAsync(refreshToken, ct)` | Exchanges a `refresh_token` for new `PsnAuthTokens`. |
| `IPsnGameService` | `GetPlayedGamesAsync(token, accountId, limit, offset, categories, ct)` | Single page from `gamelist/v2` (`limit`: 1-300). |
| `IPsnGameService` | `GetAllPlayedGamesAsync(token, accountId, categories, pageSize, ct)` | Paginates `nextOffset` across all pages. |
| `IPsnTrophyService` | `GetTrophySummaryAsync(token, accountId, ct)` | Account trophy level, points, and counts. |
| `IPsnTrophyService` | `GetTrophyTitlesAsync(token, accountId, limit, offset, ct)` | Single page of trophy titles (`limit`: 1-800). |
| `IPsnTrophyService` | `GetAllTrophyTitlesAsync(token, accountId, pageSize, ct)` | Paginates all trophy titles. |
| `IPsnTrophyService` | `GetPlatinumTitlesAsync(token, accountId, pageSize, ct)` | Filters titles where `EarnedTrophies.Platinum > 0`. |
| `IPsnTrophyService` | `GetGameTrophiesAsync(token, npCommunicationId, npServiceName, accountId, trophyGroupId, trophyType, earned, ct)` | Fetches and merges definitions and user status, sorted by `TrophyId`. |
| `IPsnTrophyService` | `GetTitleTrophyGroupsAsync(token, npCommunicationId, npServiceName, ct)` | Returns defined trophy groups (base game `default` vs DLC packs) for a title. |
| `IPsnTrophyService` | `GetGameTrophyGroupsAsync(token, npCommunicationId, npServiceName, accountId, ct)` | Merges trophy group definitions with the player's earned counts and completion percentage per group. |
| `IPsnProfileService` | `GetProfileAsync(token, accountId, ct)` | Returns `UserProfile` (`OnlineId`, avatars, PS Plus flag). |

### Underlying PSN endpoints wrapped

- Auth: `https://ca.account.sony.com/api/authz/v3/oauth/authorize` and `/token`
- Played games: `https://m.np.playstation.com/api/gamelist/v2/users/{accountId}/titles`
- Trophies: `https://m.np.playstation.com/api/trophy/v1/users/{accountId}/trophySummary`, `/trophyTitles`, and `.../npCommunicationIds/{npCommunicationId}/trophyGroups/{trophyGroupId}/trophies`
- Profile: `https://m.np.playstation.com/api/userProfile/v1/internal/users/{accountId}/profiles`

## Repository layout and local testing

- `src/PsnClient`: packable `net8.0` class library (`Abstractions`, `Services`, `Models`, `Exceptions`, `Internal`, `DependencyInjection`).
- `src/PsnClient.PlaygroundApi`: local ASP.NET Core Web API with Swagger UI (not included in the NuGet package).
- `tests/PsnClient.Tests`: xUnit test suite using mocked `HttpMessageHandler` responses (not included in the NuGet package).

Run the Playground API locally:

```bash
dotnet run --project src/PsnClient.PlaygroundApi
```

Open `http://localhost:5090/swagger`, call `POST /api/auth/npsso`, copy the returned `access_token`, click **Authorize**, and paste the token without the `Bearer ` prefix.

Available routes:
- `POST /api/auth/npsso`
- `POST /api/auth/refresh`
- `GET /api/games` (`accountId`, `limit`, `offset`, `categories`, `fetchAll`)
- `GET /api/profile` (`accountId`)
- `GET /api/trophies/summary` (`accountId`)
- `GET /api/trophies/titles` (`accountId`, `limit`, `offset`, `fetchAll`)
- `GET /api/trophies/platinums` (`accountId`)
- `GET /api/trophies/titles/{npCommunicationId}/trophies` (`npServiceName`, `accountId`, `trophyGroupId`, `trophyType`, `earned`)
- `GET /api/trophies/titles/{npCommunicationId}/groups` (`npServiceName`, `accountId`, `includeUserProgress`)

Look up `npCommunicationId` and `npServiceName` in the response from `GET /api/trophies/titles`.

Build, test, and pack:

```bash
dotnet build PsnClient.sln --configuration Release
dotnet test PsnClient.sln --configuration Release --no-build
dotnet pack src/PsnClient/PsnClient.csproj --configuration Release --no-build --output ./artifacts
```

## Notes

Sony does not offer an official public consumer API for PlayStation Network. This library calls the same internal web/mobile endpoints used by PlayStation clients with a user-supplied `npsso` token, so Sony may change routes or auth parameters without notice. Avoid aggressive polling to stay within rate limits.

## License

MIT. See [LICENSE](LICENSE).
