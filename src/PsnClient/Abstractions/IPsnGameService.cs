using PsnClient.Models.Games;

namespace PsnClient.Abstractions;

/// <summary>
/// Queries played games, playtime durations, launch counts, and cover assets from PlayStation Network.
/// </summary>
public interface IPsnGameService
{
    /// <summary>
    /// Retrieves a single page of games played by the specified PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="limit">Maximum number of titles to return per page (1 to 300).</param>
    /// <param name="offset">Zero-based pagination offset.</param>
    /// <param name="categories">Optional platform filters (see <see cref="PsnGameCategories"/>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A paginated list of played game titles with parsed playtime.</returns>
    Task<PlayedGamesResponse> GetPlayedGamesAsync(
        string accessToken,
        string accountId = "me",
        int limit = 100,
        int offset = 0,
        IEnumerable<string>? categories = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all pages of games played by the specified PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="categories">Optional platform filters (see <see cref="PsnGameCategories"/>).</param>
    /// <param name="pageSize">Number of titles requested per page (1 to 300).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The complete list of played game titles across all pages.</returns>
    Task<IReadOnlyList<PlayedGameTitle>> GetAllPlayedGamesAsync(
        string accessToken,
        string accountId = "me",
        IEnumerable<string>? categories = null,
        int pageSize = 200,
        CancellationToken cancellationToken = default);
}
