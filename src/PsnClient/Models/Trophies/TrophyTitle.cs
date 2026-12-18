using System.Text.Json.Serialization;

namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents a game's trophy summary for a PlayStation Network account.
/// </summary>
public sealed class TrophyTitle
{
    /// <summary>
    /// Gets or sets the trophy service namespace (<c>trophy</c> or <c>trophy2</c>).
    /// </summary>
    [JsonPropertyName("npServiceName")]
    public string NpServiceName { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique communication identifier for the game's trophy set (for example <c>NPWR13511_00</c>).
    /// </summary>
    [JsonPropertyName("npCommunicationId")]
    public string NpCommunicationId { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the trophy set schema version.
    /// </summary>
    [JsonPropertyName("trophySetVersion")]
    public string? TrophySetVersion { get; init; }

    /// <summary>
    /// Gets or sets the display name of the game's trophy list.
    /// </summary>
    [JsonPropertyName("trophyTitleName")]
    public string TrophyTitleName { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the trophy list, if provided.
    /// </summary>
    [JsonPropertyName("trophyTitleDetail")]
    public string? TrophyTitleDetail { get; init; }

    /// <summary>
    /// Gets or sets the icon URL for the trophy title.
    /// </summary>
    [JsonPropertyName("trophyTitleIconUrl")]
    public string? TrophyTitleIconUrl { get; init; }

    /// <summary>
    /// Gets or sets the platform string (such as <c>PS5</c>, <c>PS4</c>, or <c>PS4,PS5</c>).
    /// </summary>
    [JsonPropertyName("trophyTitlePlatform")]
    public string? TrophyTitlePlatform { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether the title contains additional trophy groups (such as DLCs).
    /// </summary>
    [JsonPropertyName("hasTrophyGroups")]
    public bool HasTrophyGroups { get; init; }

    /// <summary>
    /// Gets or sets the number of trophy groups defined for this title.
    /// </summary>
    [JsonPropertyName("trophyGroupCount")]
    public int TrophyGroupCount { get; init; }

    /// <summary>
    /// Gets or sets the user's completion percentage (0-100) for this title.
    /// </summary>
    [JsonPropertyName("progress")]
    public int Progress { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether the user has hidden this title's trophies.
    /// </summary>
    [JsonPropertyName("hiddenFlag")]
    public bool HiddenFlag { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the latest trophy update for this title.
    /// </summary>
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// Gets or sets the total trophies defined for this title.
    /// </summary>
    [JsonPropertyName("definedTrophies")]
    public TrophyCounts DefinedTrophies { get; init; } = new();

    /// <summary>
    /// Gets or sets the trophies earned by the user for this title.
    /// </summary>
    [JsonPropertyName("earnedTrophies")]
    public TrophyCounts EarnedTrophies { get; init; } = new();
}
