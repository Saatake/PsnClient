using System.Text.Json.Serialization;
using PsnClient.Internal;

namespace PsnClient.Models.Games;

/// <summary>
/// Represents a played game entry from PlayStation Network's Game List v2 API, including parsed playtime.
/// </summary>
public sealed class PlayedGameTitle
{
    /// <summary>
    /// Gets or sets the unique title identifier (for example <c>PPSA01234_00</c> or <c>CUSA07669_00</c>).
    /// </summary>
    [JsonPropertyName("titleId")]
    public string TitleId { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the default game title name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Gets or sets the localized display name based on the <c>Accept-Language</c> header.
    /// </summary>
    [JsonPropertyName("localizedName")]
    public string? LocalizedName { get; init; }

    /// <summary>
    /// Gets or sets the default cover/icon image URL.
    /// </summary>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Gets or sets the localized cover/icon image URL.
    /// </summary>
    [JsonPropertyName("localizedImageUrl")]
    public string? LocalizedImageUrl { get; init; }

    /// <summary>
    /// Gets or sets the platform category (such as <c>ps5_native_game</c> or <c>ps4_game</c>).
    /// </summary>
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Gets or sets the purchase or service classification reported by PSN.
    /// </summary>
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    /// Gets or sets the total number of times the game was launched.
    /// </summary>
    [JsonPropertyName("playCount")]
    public int PlayCount { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp when the user first played this title.
    /// </summary>
    [JsonPropertyName("firstPlayedDateTime")]
    public DateTimeOffset? FirstPlayedDateTime { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp when the user most recently played this title.
    /// </summary>
    [JsonPropertyName("lastPlayedDateTime")]
    public DateTimeOffset? LastPlayedDateTime { get; init; }

    /// <summary>
    /// Gets or sets the raw ISO-8601 duration string returned by Sony (for example <c>PT145H30M12S</c>).
    /// </summary>
    [JsonPropertyName("playDuration")]
    public string? PlayDurationRaw { get; init; }

    /// <summary>
    /// Gets the parsed total time spent playing the title.
    /// </summary>
    [JsonIgnore]
    public TimeSpan PlayDuration => Iso8601DurationParser.ParseOrZero(PlayDurationRaw);

    /// <summary>
    /// Gets the total hours played rounded to two decimal places.
    /// </summary>
    public double TotalHoursPlayed => Math.Round(PlayDuration.TotalHours, 2);

    /// <summary>
    /// Gets the best available display name, preferring <see cref="LocalizedName"/> over <see cref="Name"/>.
    /// </summary>
    public string DisplayName => LocalizedName ?? Name ?? string.Empty;

    /// <summary>
    /// Gets the best available cover image URL, preferring <see cref="LocalizedImageUrl"/> over <see cref="ImageUrl"/>.
    /// </summary>
    public string? CoverImageUrl => LocalizedImageUrl ?? ImageUrl;
}
