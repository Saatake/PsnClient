using Microsoft.AspNetCore.Mvc;
using PsnClient.Abstractions;
using PsnClient.Models.Auth;
using PsnClient.PlaygroundApi.Dtos;

namespace PsnClient.PlaygroundApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IPsnAuthService _authService;

    public AuthController(IPsnAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("npsso")]
    [ProducesResponseType(typeof(PsnAuthTokens), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PsnAuthTokens>> AuthenticateWithNpsso(
        [FromBody] NpssoAuthRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authService.AuthenticateWithNpssoAsync(request.Npsso, cancellationToken);
        return Ok(tokens);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(PsnAuthTokens), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PsnAuthTokens>> RefreshToken(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await _authService.RefreshAccessTokenAsync(request.RefreshToken, cancellationToken);
        return Ok(tokens);
    }
}
