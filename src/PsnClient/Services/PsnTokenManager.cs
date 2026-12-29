using PsnClient.Abstractions;
using PsnClient.Exceptions;
using PsnClient.Models.Auth;

namespace PsnClient.Services;

/// <summary>
/// Default thread-safe implementation of <see cref="IPsnTokenManager"/> that refreshes expired access tokens
/// using <see cref="IPsnAuthService"/> and persists them in <see cref="IPsnTokenStore"/>.
/// </summary>
public sealed class PsnTokenManager : IPsnTokenManager
{
    private readonly IPsnAuthService _authService;
    private readonly IPsnTokenStore _tokenStore;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnTokenManager"/> class.
    /// </summary>
    /// <param name="authService">The PSN authentication service used for NPSSO and refresh token exchanges.</param>
    /// <param name="tokenStore">The token store used to persist and retrieve tokens.</param>
    public PsnTokenManager(IPsnAuthService authService, IPsnTokenStore tokenStore)
    {
        ArgumentNullException.ThrowIfNull(authService);
        ArgumentNullException.ThrowIfNull(tokenStore);

        _authService = authService;
        _tokenStore = tokenStore;
    }

    /// <inheritdoc />
    public async Task<PsnAuthTokens> InitializeWithNpssoAsync(
        string npsso,
        CancellationToken cancellationToken = default)
    {
        var tokens = await _authService.AuthenticateWithNpssoAsync(npsso, cancellationToken).ConfigureAwait(false);
        await _tokenStore.SaveTokensAsync(tokens, cancellationToken).ConfigureAwait(false);
        return tokens;
    }

    /// <inheritdoc />
    public async Task<PsnAuthTokens> InitializeWithRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var tokens = await _authService.RefreshAccessTokenAsync(refreshToken, cancellationToken).ConfigureAwait(false);
        await _tokenStore.SaveTokensAsync(tokens, cancellationToken).ConfigureAwait(false);
        return tokens;
    }

    /// <inheritdoc />
    public async Task<string> GetValidAccessTokenAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        var current = await _tokenStore.GetTokensAsync(cancellationToken).ConfigureAwait(false);
        if (current is not null &&
            !forceRefresh &&
            !string.IsNullOrWhiteSpace(current.AccessToken) &&
            !current.IsExpired)
        {
            return current.AccessToken;
        }

        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Double-check after acquiring the lock in case another concurrent caller already refreshed the token.
            current = await _tokenStore.GetTokensAsync(cancellationToken).ConfigureAwait(false);
            if (current is null)
            {
                throw new PsnAuthenticationException(
                    "No PSN tokens are currently stored. Initialize the session with an NPSSO cookie or refresh token first.");
            }

            if (!forceRefresh &&
                !string.IsNullOrWhiteSpace(current.AccessToken) &&
                !current.IsExpired)
            {
                return current.AccessToken;
            }

            if (string.IsNullOrWhiteSpace(current.RefreshToken))
            {
                throw new PsnAuthenticationException(
                    "The stored PSN token bundle does not contain a refresh token. Re-authenticate with an NPSSO cookie.");
            }

            if (current.IsRefreshTokenExpired)
            {
                throw new PsnAuthenticationException(
                    "The stored PSN refresh token has expired. Re-authenticate with a new NPSSO cookie.");
            }

            var refreshed = await _authService.RefreshAccessTokenAsync(current.RefreshToken, cancellationToken)
                .ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(refreshed.RefreshToken))
            {
                refreshed = new PsnAuthTokens
                {
                    AccessToken = refreshed.AccessToken,
                    TokenType = refreshed.TokenType,
                    ExpiresIn = refreshed.ExpiresIn,
                    Scope = refreshed.Scope,
                    IdToken = refreshed.IdToken,
                    RefreshToken = current.RefreshToken,
                    RefreshTokenExpiresIn = refreshed.RefreshTokenExpiresIn > 0
                        ? refreshed.RefreshTokenExpiresIn
                        : current.RefreshTokenExpiresIn,
                    ObtainedAt = refreshed.ObtainedAt
                };
            }

            await _tokenStore.SaveTokensAsync(refreshed, cancellationToken).ConfigureAwait(false);
            return refreshed.AccessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    /// <inheritdoc />
    public Task ClearAsync(CancellationToken cancellationToken = default) =>
        _tokenStore.ClearTokensAsync(cancellationToken);
}
