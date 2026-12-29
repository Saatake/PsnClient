using Microsoft.AspNetCore.Mvc;
using PsnClient.Abstractions;

namespace PsnClient.PlaygroundApi.Controllers;

[ApiController]
[Route("api/profile")]
public sealed class ProfileController : PsnControllerBase
{
    private readonly IPsnProfileService _profileService;

    public ProfileController(IPsnProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile(
        [FromQuery] string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var profile = await _profileService.GetProfileAsync(accessToken, accountId, cancellationToken);
        return Ok(profile);
    }

    [HttpGet("resolve/{onlineId}")]
    public async Task<IActionResult> ResolveOnlineId(
        [FromRoute] string onlineId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var accountId = await _profileService.GetAccountIdByOnlineIdAsync(accessToken, onlineId, cancellationToken);
        if (accountId is null)
        {
            return NotFound(new { error = $"PSN Online ID '{onlineId}' not found." });
        }

        return Ok(new { onlineId, accountId });
    }

    [HttpGet("by-online-id/{onlineId}")]
    public async Task<IActionResult> GetProfileByOnlineId(
        [FromRoute] string onlineId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetBearerToken(out var accessToken, out var unauthorized))
        {
            return unauthorized!;
        }

        var profile = await _profileService.GetProfileByOnlineIdAsync(accessToken, onlineId, cancellationToken);
        return Ok(profile);
    }
}
