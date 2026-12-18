using PsnClient.Models.Auth;

namespace PsnClient.Abstractions;

/// <summary>
/// Handles PlayStation Network OAuth authentication using an NPSSO session cookie or refresh token.
/// </summary>
public interface IPsnAuthService
{
    /// <summary>
    /// Exchanges a 64-character PSN <c>npsso</c> cookie for a short-lived OAuth authorization code.
    /// </summary>
    /// <param name="npsso">The active <c>npsso</c> value retrieved after signing into PlayStation in a browser.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A short-lived OAuth authorization code.</returns>
    Task<string> ExchangeNpssoForAccessCodeAsync(string npsso, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exchanges an OAuth authorization code for PSN access and refresh tokens.
    /// </summary>
    /// <param name="accessCode">The authorization code returned by <see cref="ExchangeNpssoForAccessCodeAsync"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The OAuth token bundle including <see cref="PsnAuthTokens.AccessToken"/> and <see cref="PsnAuthTokens.RefreshToken"/>.</returns>
    Task<PsnAuthTokens> ExchangeAccessCodeForTokensAsync(string accessCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Authenticates directly with an <c>npsso</c> cookie by executing both the authorization code and token exchange steps.
    /// </summary>
    /// <param name="npsso">The active <c>npsso</c> value retrieved after signing into PlayStation in a browser.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The OAuth token bundle.</returns>
    Task<PsnAuthTokens> AuthenticateWithNpssoAsync(string npsso, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uses a stored PSN <c>refresh_token</c> to obtain a fresh access token without requiring a new <c>npsso</c> cookie.
    /// </summary>
    /// <param name="refreshToken">The refresh token from a previous authentication response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A refreshed OAuth token bundle.</returns>
    Task<PsnAuthTokens> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
