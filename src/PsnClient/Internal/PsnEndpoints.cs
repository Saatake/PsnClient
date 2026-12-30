namespace PsnClient.Internal;

internal static class PsnEndpoints
{
    public const string AuthorizeUrl = "https://ca.account.sony.com/api/authz/v3/oauth/authorize";
    public const string TokenUrl = "https://ca.account.sony.com/api/authz/v3/oauth/token";
    public const string UniversalSearchUrl = "https://m.np.playstation.com/api/search/v1/universalSearch";

    public static string PlayedGames(string accountId) =>
        $"https://m.np.playstation.com/api/gamelist/v2/users/{Uri.EscapeDataString(accountId)}/titles";

    public static string TrophySummary(string accountId) =>
        $"https://m.np.playstation.com/api/trophy/v1/users/{Uri.EscapeDataString(accountId)}/trophySummary";

    public static string TrophyTitles(string accountId) =>
        $"https://m.np.playstation.com/api/trophy/v1/users/{Uri.EscapeDataString(accountId)}/trophyTitles";

    public static string TitleTrophies(string npCommunicationId, string trophyGroupId) =>
        $"https://m.np.playstation.com/api/trophy/v1/npCommunicationIds/{Uri.EscapeDataString(npCommunicationId)}/trophyGroups/{Uri.EscapeDataString(trophyGroupId)}/trophies";

    public static string UserTitleTrophies(string accountId, string npCommunicationId, string trophyGroupId) =>
        $"https://m.np.playstation.com/api/trophy/v1/users/{Uri.EscapeDataString(accountId)}/npCommunicationIds/{Uri.EscapeDataString(npCommunicationId)}/trophyGroups/{Uri.EscapeDataString(trophyGroupId)}/trophies";

    public static string TitleTrophyGroups(string npCommunicationId) =>
        $"https://m.np.playstation.com/api/trophy/v1/npCommunicationIds/{Uri.EscapeDataString(npCommunicationId)}/trophyGroups";

    public static string UserTitleTrophyGroups(string accountId, string npCommunicationId) =>
        $"https://m.np.playstation.com/api/trophy/v1/users/{Uri.EscapeDataString(accountId)}/npCommunicationIds/{Uri.EscapeDataString(npCommunicationId)}/trophyGroups";

    public static string UserProfile(string accountId) =>
        $"https://m.np.playstation.com/api/userProfile/v1/internal/users/{Uri.EscapeDataString(accountId)}/profiles";
}
