using PsnClient.Models.Auth;

namespace PsnClient.Abstractions;

/// <summary>
/// Manages long-lived PlayStation Network sessions by storing OAuth tokens in <see cref="IPsnTokenStore"/>
/// and automatically refreshing expired access tokens in a thread-safe manner.
/// </summary>
public interface IPsnTokenManager
{
    /// <summary>
    /// Authenticates using an <c>npsso</c> cookie and saves the resulting tokens in the configured <see cref="IPsnTokenStore"/>.
    /// </summary>
    /// <param name="npsso">The active 64-character <c>npsso</c> cookie.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The newly obtained token bundle.</returns>
    Task<PsnAuthTokens> InitializeWithNpssoAsync(string npsso, CancellationToken cancellationToken = default);

    /// <summary>
    /// Authenticates using an existing <c>refresh_token</c> and saves the refreshed tokens in the configured <see cref="IPsnTokenStore"/>.
    /// </summary>
    /// <param name="refreshToken">A valid PSN refresh token.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The refreshed token bundle.</returns>
    Task<PsnAuthTokens> InitializeWithRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a valid bearer <c>access_token</c>, automatically refreshing it via the stored <c>refresh_token</c>
    /// when expired or when <paramref name="forceRefresh"/> is <c>true</c>.
    /// </summary>
    /// <param name="forceRefresh">When <c>true</c>, refreshes the token even if it has not yet expired.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A valid OAuth bearer access token.</returns>
    Task<string> GetValidAccessTokenAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all tokens from the configured <see cref="IPsnTokenStore"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task ClearAsync(CancellationToken cancellationToken = default);
}
