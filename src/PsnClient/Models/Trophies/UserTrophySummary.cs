using System.Text.Json.Serialization;

namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents an overview of a PlayStation Network account's trophy progression.
/// </summary>
public sealed class UserTrophySummary
{
    /// <summary>
    /// Gets or sets the numeric PSN account identifier.
    /// </summary>
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// Gets or sets the user's current PSN trophy level.
    /// </summary>
    [JsonPropertyName("trophyLevel")]
    public int TrophyLevel { get; init; }

    /// <summary>
    /// Gets or sets the user's accumulated trophy points.
    /// </summary>
    [JsonPropertyName("trophyPoint")]
    public int TrophyPoint { get; init; }

    /// <summary>
    /// Gets or sets the point threshold for the start of the current trophy level.
    /// </summary>
    [JsonPropertyName("trophyLevelBasePoint")]
    public int TrophyLevelBasePoint { get; init; }

    /// <summary>
    /// Gets or sets the point threshold required to reach the next trophy level.
    /// </summary>
    [JsonPropertyName("trophyLevelNextPoint")]
    public int TrophyLevelNextPoint { get; init; }

    /// <summary>
    /// Gets or sets the percentage progress (0-100) toward the next trophy level.
    /// </summary>
    [JsonPropertyName("progress")]
    public int Progress { get; init; }

    /// <summary>
    /// Gets or sets the PSN trophy tier bracket.
    /// </summary>
    [JsonPropertyName("tier")]
    public int Tier { get; init; }

    /// <summary>
    /// Gets or sets the aggregate counts of earned trophies across all games.
    /// </summary>
    [JsonPropertyName("earnedTrophies")]
    public TrophyCounts EarnedTrophies { get; init; } = new();
}
