using System.Text.Json.Serialization;

namespace PsnClient.Models.Profile;

/// <summary>
/// Represents a PlayStation Network profile avatar image variant.
/// </summary>
public sealed class AvatarUrl
{
    /// <summary>
    /// Gets or sets the avatar size code (such as <c>s</c>, <c>m</c>, <c>l</c>, or <c>xl</c>).
    /// </summary>
    [JsonPropertyName("size")]
    public string Size { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the image URL for the avatar.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;
}
