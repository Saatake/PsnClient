using System.Text.Json.Serialization;

namespace PsnClient.Models.Games;

/// <summary>
/// Represents a paginated response from PSN's played games endpoint.
/// </summary>
public sealed class PlayedGamesResponse
{
    /// <summary>
    /// Gets or sets the played game titles in the current page.
    /// </summary>
    [JsonPropertyName("titles")]
    public IReadOnlyList<PlayedGameTitle> Titles { get; init; } = Array.Empty<PlayedGameTitle>();

    /// <summary>
    /// Gets or sets the offset for the next page, or <c>null</c> if there are no more pages.
    /// </summary>
    [JsonPropertyName("nextOffset")]
    public int? NextOffset { get; init; }

    /// <summary>
    /// Gets or sets the offset for the previous page, if applicable.
    /// </summary>
    [JsonPropertyName("previousOffset")]
    public int? PreviousOffset { get; init; }

    /// <summary>
    /// Gets or sets the total number of played titles matching the query.
    /// </summary>
    [JsonPropertyName("totalItemCount")]
    public int TotalItemCount { get; init; }
}
