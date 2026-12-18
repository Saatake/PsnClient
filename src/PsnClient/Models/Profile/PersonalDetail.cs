using System.Text.Json.Serialization;

namespace PsnClient.Models.Profile;

/// <summary>
/// Represents optional real-name details exposed by a PlayStation Network user profile.
/// </summary>
public sealed class PersonalDetail
{
    /// <summary>
    /// Gets or sets the user's first name, if visible.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// Gets or sets the user's last name, if visible.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }
}
