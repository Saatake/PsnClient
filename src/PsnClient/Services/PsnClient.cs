using PsnClient.Abstractions;

namespace PsnClient.Services;

/// <summary>
/// Default implementation of <see cref="IPsnClient"/> aggregating all PSN API services.
/// </summary>
public sealed class PsnClient : IPsnClient
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PsnClient"/> class.
    /// </summary>
    /// <param name="auth">The authentication service.</param>
    /// <param name="games">The played games service.</param>
    /// <param name="trophies">The trophy service.</param>
    /// <param name="profile">The user profile service.</param>
    public PsnClient(
        IPsnAuthService auth,
        IPsnGameService games,
        IPsnTrophyService trophies,
        IPsnProfileService profile)
    {
        ArgumentNullException.ThrowIfNull(auth);
        ArgumentNullException.ThrowIfNull(games);
        ArgumentNullException.ThrowIfNull(trophies);
        ArgumentNullException.ThrowIfNull(profile);

        Auth = auth;
        Games = games;
        Trophies = trophies;
        Profile = profile;
    }

    /// <inheritdoc />
    public IPsnAuthService Auth { get; }

    /// <inheritdoc />
    public IPsnGameService Games { get; }

    /// <inheritdoc />
    public IPsnTrophyService Trophies { get; }

    /// <inheritdoc />
    public IPsnProfileService Profile { get; }
}
