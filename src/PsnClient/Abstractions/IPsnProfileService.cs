using PsnClient.Models.Profile;

namespace PsnClient.Abstractions;

/// <summary>
/// Queries user profile details from PlayStation Network.
/// </summary>
public interface IPsnProfileService
{
    /// <summary>
    /// Retrieves profile information (Online ID, avatars, PlayStation Plus status) for a PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> to resolve the authenticated user automatically.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The user's PSN profile.</returns>
    Task<UserProfile> GetProfileAsync(
        string accessToken,
        string accountId = "me",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves a public PlayStation Network Online ID (gamertag) to its numeric <c>accountId</c>
    /// using PSN's universal search endpoint.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="onlineId">The exact PSN Online ID to resolve (matched case-insensitively).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The numeric <c>accountId</c> if an exact match is found; otherwise <c>null</c>.</returns>
    Task<string?> GetAccountIdByOnlineIdAsync(
        string accessToken,
        string onlineId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves profile information for a PlayStation Network account by its public Online ID (gamertag).
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="onlineId">The exact PSN Online ID to look up.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The user's PSN profile.</returns>
    Task<UserProfile> GetProfileByOnlineIdAsync(
        string accessToken,
        string onlineId,
        CancellationToken cancellationToken = default);
}
