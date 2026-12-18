using System.Globalization;

namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents an individual game trophy combining Sony's trophy metadata with the player's earned status and rarity.
/// </summary>
public sealed class GameTrophy
{
    /// <summary>
    /// Gets or sets the numeric identifier of the trophy within the title's trophy set.
    /// </summary>
    public int TrophyId { get; init; }

    /// <summary>
    /// Gets or sets the trophy grade (such as <c>platinum</c>, <c>gold</c>, <c>silver</c>, or <c>bronze</c>).
    /// </summary>
    public string TrophyType { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this trophy is marked as hidden/secret.
    /// </summary>
    public bool TrophyHidden { get; init; }

    /// <summary>
    /// Gets or sets the trophy name, or <c>null</c> if concealed for an unearned hidden trophy.
    /// </summary>
    public string? TrophyName { get; init; }

    /// <summary>
    /// Gets or sets the trophy unlock requirement description, or <c>null</c> if concealed.
    /// </summary>
    public string? TrophyDetail { get; init; }

    /// <summary>
    /// Gets or sets the trophy icon image URL.
    /// </summary>
    public string? TrophyIconUrl { get; init; }

    /// <summary>
    /// Gets or sets the trophy group identifier (such as <c>default</c> for base game or <c>001</c> for DLC).
    /// </summary>
    public string? TrophyGroupId { get; init; }

    /// <summary>
    /// Gets or sets the target numeric value for progress-tracked PS5 trophies, if applicable.
    /// </summary>
    public string? TrophyProgressTargetValue { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether the user has earned this trophy.
    /// </summary>
    public bool Earned { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp when the user earned this trophy, if unlocked.
    /// </summary>
    public DateTimeOffset? EarnedDateTime { get; init; }

    /// <summary>
    /// Gets or sets Sony's rarity tier code (<c>0</c> = Ultra Rare, <c>1</c> = Very Rare, <c>2</c> = Rare, <c>3</c> = Common).
    /// </summary>
    public int? TrophyRare { get; init; }

    /// <summary>
    /// Gets or sets the raw global earn percentage string returned by Sony (for example <c>4.2</c>).
    /// </summary>
    public string? TrophyEarnedRate { get; init; }

    /// <summary>
    /// Gets the parsed global earn percentage as a floating-point number, or <c>null</c> if unavailable or unparseable.
    /// </summary>
    public double? EarnedRatePercent =>
        double.TryParse(TrophyEarnedRate, NumberStyles.Float, CultureInfo.InvariantCulture, out var rate)
            ? rate
            : null;

    /// <summary>
    /// Gets or sets the user's current progress value for progress-tracked trophies, if available.
    /// </summary>
    public string? Progress { get; init; }

    /// <summary>
    /// Gets or sets the user's percentage completion toward this trophy's progress target, if available.
    /// </summary>
    public int? ProgressRate { get; init; }
}
