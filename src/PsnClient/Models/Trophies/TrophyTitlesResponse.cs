using System.Text.Json.Serialization;

namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents a paginated response from PSN's trophy titles endpoint.
/// </summary>
public sealed class TrophyTitlesResponse
{
    /// <summary>
    /// Gets or sets the trophy titles in the current page.
    /// </summary>
    [JsonPropertyName("trophyTitles")]
    public IReadOnlyList<TrophyTitle> TrophyTitles { get; init; } = Array.Empty<TrophyTitle>();

    /// <summary>
    /// Gets or sets the total number of trophy titles associated with the account.
    /// </summary>
    [JsonPropertyName("totalItemCount")]
    public int TotalItemCount { get; init; }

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
}
