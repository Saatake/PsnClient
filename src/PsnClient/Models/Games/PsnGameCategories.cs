namespace PsnClient.Models.Games;

/// <summary>
/// Well-known platform category filters accepted by Sony's played games endpoint.
/// </summary>
public static class PsnGameCategories
{
    /// <summary>
    /// PlayStation 4 games.
    /// </summary>
    public const string Ps4Game = "ps4_game";

    /// <summary>
    /// Native PlayStation 5 games.
    /// </summary>
    public const string Ps5NativeGame = "ps5_native_game";

    /// <summary>
    /// PlayStation PC games.
    /// </summary>
    public const string PsPcGame = "pspc_game";
}
