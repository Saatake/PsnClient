using System.Text.Json.Serialization;

namespace PsnClient.Models.Trophies;

/// <summary>
/// Represents a breakdown of PlayStation trophies by rarity tier.
/// </summary>
public sealed class TrophyCounts
{
    /// <summary>
    /// Gets or sets the number of bronze trophies.
    /// </summary>
    [JsonPropertyName("bronze")]
    public int Bronze { get; init; }

    /// <summary>
    /// Gets or sets the number of silver trophies.
    /// </summary>
    [JsonPropertyName("silver")]
    public int Silver { get; init; }

    /// <summary>
    /// Gets or sets the number of gold trophies.
    /// </summary>
    [JsonPropertyName("gold")]
    public int Gold { get; init; }

    /// <summary>
    /// Gets or sets the number of platinum trophies.
    /// </summary>
    [JsonPropertyName("platinum")]
    public int Platinum { get; init; }

    /// <summary>
    /// Gets the total number of trophies across all tiers.
    /// </summary>
    public int Total => Bronze + Silver + Gold + Platinum;
}
