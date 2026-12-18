namespace PsnClient.Internal;

internal static class PsnConstants
{
    public const string ClientId = "09515159-7237-4370-9b40-3806e67c0891";
    public const string BasicAuthHeaderValue = "MDk1MTUxNTktNzIzNy00MzcwLTliNDAtMzgwNmU2N2MwODkxOnVjUGprYTV0bnRCMktxc1A=";
    public const string RedirectUri = "com.scee.psxandroid.scecompcall://redirect";
    public const string Scope = "psn:mobile.v2.core psn:clientapp";

    public const string AuthHttpClientName = "PsnClient.Auth";
    public const string ApiHttpClientName = "PsnClient.Api";
}
