using Microsoft.AspNetCore.Mvc;
using PsnClient.Abstractions;

namespace PsnClient.PlaygroundApi.Controllers;

[ApiController]
[Route("api/trophies")]
public sealed class TrophiesController : PsnControllerBase
{
    private readonly IPsnTrophyService _trophyService;

    public TrophiesController(IPsnTrophyService trophyService)
    {
        _trophyService = trophyService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var summary = await _trophyService.GetTrophySummaryAsync(accessToken, accountId, cancellationToken);
        return Ok(summary);
    }

    [HttpGet("titles")]
    public async Task<IActionResult> GetTitles(
        [FromQuery] string accountId = "me",
        [FromQuery] int limit = 100,
        [FromQuery] int offset = 0,
        [FromQuery] bool fetchAll = false,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        if (fetchAll)
        {
            var allTitles = await _trophyService.GetAllTrophyTitlesAsync(
                accessToken,
                accountId,
                pageSize: limit,
                cancellationToken);

            return Ok(new
            {
                totalItemCount = allTitles.Count,
                trophyTitles = allTitles
            });
        }

        var page = await _trophyService.GetTrophyTitlesAsync(
            accessToken,
            accountId,
            limit,
            offset,
            cancellationToken);

        return Ok(page);
    }

    [HttpGet("platinums")]
    public async Task<IActionResult> GetPlatinums(
        [FromQuery] string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var platinums = await _trophyService.GetPlatinumTitlesAsync(
            accessToken,
            accountId,
            cancellationToken: cancellationToken);

        return Ok(new
        {
            totalItemCount = platinums.Count,
            trophyTitles = platinums
        });
    }

    [HttpGet("titles/{npCommunicationId}/trophies")]
    public async Task<IActionResult> GetGameTrophies(
        [FromRoute] string npCommunicationId,
        [FromQuery] string? npServiceName = "trophy2",
        [FromQuery] string accountId = "me",
        [FromQuery] string trophyGroupId = "all",
        [FromQuery] string? trophyType = null,
        [FromQuery] bool? earned = null,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var trophies = await _trophyService.GetGameTrophiesAsync(
            accessToken,
            npCommunicationId,
            npServiceName,
            accountId,
            trophyGroupId,
            trophyType,
            earned,
            cancellationToken);

        return Ok(new
        {
            totalItemCount = trophies.Count,
            trophies
        });
    }

    [HttpGet("titles/{npCommunicationId}/groups")]
    public async Task<IActionResult> GetTrophyGroups(
        [FromRoute] string npCommunicationId,
        [FromQuery] string? npServiceName = "trophy2",
        [FromQuery] string? accountId = "me",
        [FromQuery] bool includeUserProgress = true,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var groups = includeUserProgress
            ? await _trophyService.GetGameTrophyGroupsAsync(
                accessToken,
                npCommunicationId,
                npServiceName,
                accountId ?? "me",
                cancellationToken)
            : await _trophyService.GetTitleTrophyGroupsAsync(
                accessToken,
                npCommunicationId,
                npServiceName,
                cancellationToken);

        return Ok(groups);
    }
}
