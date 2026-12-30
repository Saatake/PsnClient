namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents the trophy group breakdown for a game title, separating base game trophies from DLC packs
/// and optionally including a player's progress per group.
/// </summary>
public sealed class TitleTrophyGroupsResponse
{
    /// <summary>
    /// Gets or sets the trophy set version string (for example <c>01.04</c>).
    /// </summary>
    public string? TrophySetVersion { get; init; }

    /// <summary>
    /// Gets or sets the game title name.
    /// </summary>
    public string? TrophyTitleName { get; init; }

    /// <summary>
    /// Gets or sets the game title description, if provided by Sony.
    /// </summary>
    public string? TrophyTitleDetail { get; init; }

    /// <summary>
    /// Gets or sets the game title icon image URL.
    /// </summary>
    public string? TrophyTitleIconUrl { get; init; }

    /// <summary>
    /// Gets or sets the platform string associated with the trophy set (for example <c>PS4</c> or <c>PS5</c>).
    /// </summary>
    public string? TrophyTitlePlatform { get; init; }

    /// <summary>
    /// Gets or sets the total trophies defined across all groups in this title.
    /// </summary>
    public TrophyCounts DefinedTrophies { get; init; } = new();

    /// <summary>
    /// Gets or sets a value indicating whether the title is hidden on the player's profile, when user progress was requested.
    /// </summary>
    public bool? HiddenFlag { get; init; }

    /// <summary>
    /// Gets or sets the player's overall completion percentage (0-100) across the entire title, when user progress was requested.
    /// </summary>
    public int? Progress { get; init; }

    /// <summary>
    /// Gets or sets the player's overall earned trophy counts across all groups, when user progress was requested.
    /// </summary>
    public TrophyCounts? EarnedTrophies { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the player's most recent trophy update for this title, when user progress was requested.
    /// </summary>
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// Gets or sets the list of trophy groups (base game and DLC packs) for this title.
    /// </summary>
    public IReadOnlyList<TrophyGroup> TrophyGroups { get; init; } = Array.Empty<TrophyGroup>();
}
