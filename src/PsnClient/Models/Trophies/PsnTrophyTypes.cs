namespace PsnClient.Models.Trophies;

/// <summary>
/// Well-known PlayStation Network trophy grade identifiers.
/// </summary>
public static class PsnTrophyTypes
{
    /// <summary>
    /// Bronze trophy grade.
    /// </summary>
    public const string Bronze = "bronze";

    /// <summary>
    /// Silver trophy grade.
    /// </summary>
    public const string Silver = "silver";

    /// <summary>
    /// Gold trophy grade.
    /// </summary>
    public const string Gold = "gold";

    /// <summary>
    /// Platinum trophy grade.
    /// </summary>
    public const string Platinum = "platinum";

    internal static bool IsValid(string trophyType) =>
        string.Equals(trophyType, Bronze, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(trophyType, Silver, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(trophyType, Gold, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(trophyType, Platinum, StringComparison.OrdinalIgnoreCase);
}
