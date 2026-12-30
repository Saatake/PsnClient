using PsnClient.Models.Trophies;

namespace PsnClient.Abstractions;

/// <summary>
/// Queries trophy levels, summaries, and per-title trophy progress from PlayStation Network.
/// </summary>
public interface IPsnTrophyService
{
    /// <summary>
    /// Retrieves the overall trophy summary for the specified PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The account's trophy level, points, and earned trophy totals.</returns>
    Task<UserTrophySummary> GetTrophySummaryAsync(
        string accessToken,
        string accountId = "me",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single page of game trophy titles and completion percentages for the specified PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="limit">Maximum number of trophy titles to return per page (1 to 800).</param>
    /// <param name="offset">Zero-based pagination offset.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A paginated list of trophy titles.</returns>
    Task<TrophyTitlesResponse> GetTrophyTitlesAsync(
        string accessToken,
        string accountId = "me",
        int limit = 100,
        int offset = 0,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all pages of trophy titles associated with the specified PSN account.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="pageSize">Number of trophy titles requested per page (1 to 800).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The complete list of trophy titles across all pages.</returns>
    Task<IReadOnlyList<TrophyTitle>> GetAllTrophyTitlesAsync(
        string accessToken,
        string accountId = "me",
        int pageSize = 200,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all trophy titles for which the specified PSN account has earned a platinum trophy.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="pageSize">Number of trophy titles requested per page (1 to 800).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>All platinumed trophy titles for the account.</returns>
    Task<IReadOnlyList<TrophyTitle>> GetPlatinumTitlesAsync(
        string accessToken,
        string accountId = "me",
        int pageSize = 200,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all trophies for a specific game title, merging trophy metadata with the player's earned status and rarity.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="npCommunicationId">The game's unique trophy communication ID (for example <c>NPWR20188_00</c>).</param>
    /// <param name="npServiceName">
    /// The PSN trophy service namespace (<c>trophy2</c> for PS5/PC, <c>trophy</c> for PS3/PS4/Vita, or <c>null</c> to omit).
    /// </param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="trophyGroupId">The trophy group identifier (such as <c>all</c>, <c>default</c>, or <c>001</c>).</param>
    /// <param name="trophyType">Optional trophy grade filter (<c>bronze</c>, <c>silver</c>, <c>gold</c>, or <c>platinum</c>).</param>
    /// <param name="earned">Optional completion filter (<c>true</c> for earned only, <c>false</c> for unearned only).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The merged list of trophies ordered by <see cref="GameTrophy.TrophyId"/>.</returns>
    Task<IReadOnlyList<GameTrophy>> GetGameTrophiesAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        string accountId = "me",
        string trophyGroupId = "all",
        string? trophyType = null,
        bool? earned = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the defined trophy groups (base game <c>default</c> and DLC packs) for a specific game title
    /// from <c>GET /api/trophy/v1/npCommunicationIds/{npCommunicationId}/trophyGroups</c>.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="npCommunicationId">The game's unique trophy communication ID (for example <c>NPWR20188_00</c>).</param>
    /// <param name="npServiceName">
    /// The PSN trophy service namespace (<c>trophy2</c> for PS5/PC, <c>trophy</c> for PS3/PS4/Vita, or <c>null</c> to omit).
    /// </param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The title metadata and defined trophy groups.</returns>
    Task<TitleTrophyGroupsResponse> GetTitleTrophyGroupsAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves trophy groups for a specific game title merged with the player's earned counts and completion percentage per group,
    /// allowing callers to separate base game platinum progress from DLC trophy groups.
    /// </summary>
    /// <param name="accessToken">A valid PSN OAuth bearer access token.</param>
    /// <param name="npCommunicationId">The game's unique trophy communication ID (for example <c>NPWR20188_00</c>).</param>
    /// <param name="npServiceName">
    /// The PSN trophy service namespace (<c>trophy2</c> for PS5/PC, <c>trophy</c> for PS3/PS4/Vita, or <c>null</c> to omit).
    /// </param>
    /// <param name="accountId">The numeric PSN account ID, or <c>me</c> for the authenticated user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The title metadata and trophy groups merged with user progress per group.</returns>
    Task<TitleTrophyGroupsResponse> GetGameTrophyGroupsAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        string accountId = "me",
        CancellationToken cancellationToken = default);
}
