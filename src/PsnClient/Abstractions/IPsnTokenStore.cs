using PsnClient.Models.Auth;

namespace PsnClient.Abstractions;

/// <summary>
/// Persists and retrieves PlayStation Network OAuth token bundles across requests or sessions.
/// Implement this interface to store tokens in a database, encrypted store, or distributed cache.
/// </summary>
public interface IPsnTokenStore
{
    /// <summary>
    /// Retrieves the currently stored token bundle, or <c>null</c> if none has been saved.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The stored <see cref="PsnAuthTokens"/>, or <c>null</c>.</returns>
    Task<PsnAuthTokens?> GetTokensAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves or replaces the current token bundle.
    /// </summary>
    /// <param name="tokens">The token bundle to persist.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task SaveTokensAsync(PsnAuthTokens tokens, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes any stored token bundle.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task ClearTokensAsync(CancellationToken cancellationToken = default);
}
