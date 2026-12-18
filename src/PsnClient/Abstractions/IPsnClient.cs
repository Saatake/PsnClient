namespace PsnClient.Abstractions;

/// <summary>
/// Unified facade aggregating all PlayStation Network API services.
/// </summary>
public interface IPsnClient
{
    /// <summary>
    /// Gets the PSN OAuth authentication service.
    /// </summary>
    IPsnAuthService Auth { get; }

    /// <summary>
    /// Gets the PSN played games and playtime service.
    /// </summary>
    IPsnGameService Games { get; }

    /// <summary>
    /// Gets the PSN trophy summary and titles service.
    /// </summary>
    IPsnTrophyService Trophies { get; }

    /// <summary>
    /// Gets the PSN user profile service.
    /// </summary>
    IPsnProfileService Profile { get; }
}
