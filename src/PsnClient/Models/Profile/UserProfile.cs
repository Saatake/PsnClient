using System.Text.Json.Serialization;

namespace PsnClient.Models.Profile;

/// <summary>
/// Represents a PlayStation Network user profile returned by the internal profile endpoint.
/// </summary>
public sealed class UserProfile
{
    /// <summary>
    /// Gets or sets the numeric PSN account identifier.
    /// </summary>
    [JsonPropertyName("accountId")]
    public string? AccountId { get; set; }

    /// <summary>
    /// Gets or sets the public PSN Online ID (gamertag).
    /// </summary>
    [JsonPropertyName("onlineId")]
    public string OnlineId { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's "About Me" bio text.
    /// </summary>
    [JsonPropertyName("aboutMe")]
    public string? AboutMe { get; init; }

    /// <summary>
    /// Gets or sets the language codes configured on the user's profile.
    /// </summary>
    [JsonPropertyName("languages")]
    public IReadOnlyList<string> Languages { get; init; } = Array.Empty<string>();

    /// <summary>
    /// Gets or sets a value indicating whether the user has an active PlayStation Plus subscription.
    /// </summary>
    [JsonPropertyName("isPlus")]
    public bool IsPlus { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether the profile is officially verified by Sony.
    /// </summary>
    [JsonPropertyName("isOfficiallyVerified")]
    public bool IsOfficiallyVerified { get; init; }

    /// <summary>
    /// Gets or sets the list of avatar images in multiple sizes.
    /// </summary>
    [JsonPropertyName("avatars")]
    public IReadOnlyList<AvatarUrl> Avatars { get; init; } = Array.Empty<AvatarUrl>();

    /// <summary>
    /// Gets or sets the optional personal detail block, if shared by privacy settings.
    /// </summary>
    [JsonPropertyName("personalDetail")]
    public PersonalDetail? PersonalDetail { get; init; }
}
