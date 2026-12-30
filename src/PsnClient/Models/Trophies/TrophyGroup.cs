namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents a single trophy group within a game title (such as <c>default</c> for the base game or <c>001</c> for a DLC pack),
/// optionally combined with a player's completion progress for that group.
/// </summary>
public sealed class TrophyGroup
{
    /// <summary>
    /// Gets or sets the trophy group identifier (for example <c>default</c> for the base game or <c>001</c> for DLC).
    /// </summary>
    public string TrophyGroupId { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name of the trophy group.
    /// </summary>
    public string? TrophyGroupName { get; init; }

    /// <summary>
    /// Gets or sets the description of the trophy group, if provided by Sony.
    /// </summary>
    public string? TrophyGroupDetail { get; init; }

    /// <summary>
    /// Gets or sets the icon image URL for the trophy group.
    /// </summary>
    public string? TrophyGroupIconUrl { get; init; }

    /// <summary>
    /// Gets or sets the total trophies defined in this group by grade.
    /// </summary>
    public TrophyCounts DefinedTrophies { get; init; } = new();

    /// <summary>
    /// Gets or sets the player's completion percentage (0-100) for this trophy group, when user progress was requested.
    /// </summary>
    public int? Progress { get; init; }

    /// <summary>
    /// Gets or sets the player's earned trophy counts for this trophy group, when user progress was requested.
    /// </summary>
    public TrophyCounts? EarnedTrophies { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the player's most recent trophy update in this group, if available.
    /// </summary>
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// Gets a value indicating whether this trophy group represents the base game (<c>default</c>) rather than DLC.
    /// </summary>
    public bool IsBaseGame => string.Equals(TrophyGroupId, "default", StringComparison.OrdinalIgnoreCase);
}
