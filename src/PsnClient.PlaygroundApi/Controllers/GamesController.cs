using Microsoft.AspNetCore.Mvc;
using PsnClient.Abstractions;

namespace PsnClient.PlaygroundApi.Controllers;

[ApiController]
[Route("api/games")]
public sealed class GamesController : PsnControllerBase
{
    private readonly IPsnGameService _gameService;

    public GamesController(IPsnGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet]
    public async Task<IActionResult> GetGames(
        [FromQuery] string accountId = "me",
        [FromQuery] int limit = 100,
        [FromQuery] int offset = 0,
        [FromQuery] string? categories = null,
        [FromQuery] bool fetchAll = false,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var categoryList = string.IsNullOrWhiteSpace(categories)
            ? null
            : categories.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (fetchAll)
        {
            var allGames = await _gameService.GetAllPlayedGamesAsync(
                accessToken,
                accountId,
                categoryList,
                pageSize: limit,
                cancellationToken);

            return Ok(new
            {
                totalItemCount = allGames.Count,
                titles = allGames
            });
        }

        var page = await _gameService.GetPlayedGamesAsync(
            accessToken,
            accountId,
            limit,
            offset,
            categoryList,
            cancellationToken);

        return Ok(page);
    }
}
