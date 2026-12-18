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
}
