using System.Text.Json.Serialization;

namespace PsnClient.Models.Auth;

/// <summary>
/// Represents the OAuth tokens returned by PlayStation Network authentication endpoints.
/// </summary>
public sealed class PsnAuthTokens
{
    /// <summary>
    /// Gets or sets the OAuth bearer access token used to authenticate PSN API requests.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the token type (typically <c>bearer</c>).
    /// </summary>
    [JsonPropertyName("token_type")]
    public string TokenType { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the access token lifetime in seconds.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }

    /// <summary>
    /// Gets or sets the granted OAuth scopes.
    /// </summary>
    [JsonPropertyName("scope")]
    public string Scope { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the JWT identity token, when returned by Sony's OAuth server.
    /// </summary>
    [JsonPropertyName("id_token")]
    public string? IdToken { get; init; }

    /// <summary>
    /// Gets or sets the long-lived refresh token used to obtain new access tokens without re-supplying an NPSSO cookie.
    /// </summary>
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh token lifetime in seconds.
    /// </summary>
    [JsonPropertyName("refresh_token_expires_in")]
    public int RefreshTokenExpiresIn { get; init; }

    /// <summary>
    /// Gets or sets the UTC timestamp when these tokens were obtained.
    /// </summary>
    public DateTimeOffset ObtainedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets the estimated UTC expiration timestamp for <see cref="AccessToken"/>.
    /// </summary>
    public DateTimeOffset ExpiresAt => ObtainedAt.AddSeconds(ExpiresIn);

    /// <summary>
    /// Gets the estimated UTC expiration timestamp for <see cref="RefreshToken"/>.
    /// </summary>
    public DateTimeOffset RefreshTokenExpiresAt => ObtainedAt.AddSeconds(RefreshTokenExpiresIn);

    /// <summary>
    /// Gets a value indicating whether <see cref="AccessToken"/> has expired (with a 30-second safety margin).
    /// </summary>
    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt.AddSeconds(-30);

    /// <summary>
    /// Gets a value indicating whether <see cref="RefreshToken"/> has expired (with a 30-second safety margin),
    /// when <see cref="RefreshTokenExpiresIn"/> is populated.
    /// </summary>
    public bool IsRefreshTokenExpired =>
        RefreshTokenExpiresIn > 0 && DateTimeOffset.UtcNow >= RefreshTokenExpiresAt.AddSeconds(-30);
}
