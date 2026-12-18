namespace PsnClient.Models.Auth;

/// <summary>
/// Configuration options for the PlayStation Network HTTP client services.
/// </summary>
public sealed class PsnClientOptions
{
    /// <summary>
    /// Gets or sets the <c>Accept-Language</c> header sent on PSN API requests (for localized game titles and assets).
    /// Defaults to <c>en-US</c>.
    /// </summary>
    public string AcceptLanguage { get; set; } = "en-US";

    /// <summary>
    /// Gets or sets the HTTP request timeout applied to PSN API and authentication requests.
    /// Defaults to 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}
