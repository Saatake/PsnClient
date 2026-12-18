using System.Net.Http.Headers;
using System.Text.Json;
using PsnClient.Abstractions;
using PsnClient.Exceptions;
using PsnClient.Internal;
using PsnClient.Models.Auth;

namespace PsnClient.Services;

/// <summary>
/// Default implementation of <see cref="IPsnAuthService"/> communicating with Sony's OAuth endpoints.
/// </summary>
public sealed class PsnAuthService : IPsnAuthService
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnAuthService"/> class.
    /// </summary>
    /// <param name="httpClient">
    /// The HTTP client used for Sony OAuth requests. For NPSSO exchange, the underlying handler must have
    /// automatic redirects disabled (<c>AllowAutoRedirect = false</c>).
    /// </param>
    public PsnAuthService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<string> ExchangeNpssoForAccessCodeAsync(string npsso, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(npsso);

        var authorizeUrl = $"{PsnEndpoints.AuthorizeUrl}" +
                           "?access_type=offline" +
                           $"&client_id={Uri.EscapeDataString(PsnConstants.ClientId)}" +
                           $"&redirect_uri={Uri.EscapeDataString(PsnConstants.RedirectUri)}" +
                           "&response_type=code" +
                           $"&scope={Uri.EscapeDataString(PsnConstants.Scope)}";

        using var request = new HttpRequestMessage(HttpMethod.Get, authorizeUrl);
        request.Headers.TryAddWithoutValidation("Cookie", $"npsso={npsso.Trim()}");

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        var statusCode = (int)response.StatusCode;
        if (statusCode is < 300 or >= 400)
        {
            await PsnHttpHelper.EnsureSuccessOrThrowAsync(response, isAuthEndpoint: true, cancellationToken)
                .ConfigureAwait(false);

            throw new PsnAuthenticationException(
                "Sony OAuth authorize endpoint did not redirect with an authorization code. Verify that the NPSSO cookie is valid and not expired.",
                response.StatusCode);
        }

        var location = response.Headers.Location
            ?? throw new PsnAuthenticationException(
                "Sony OAuth authorize endpoint returned a redirect without a Location header.",
                response.StatusCode);

        var redirectUri = location.IsAbsoluteUri
            ? location
            : new Uri(new Uri(PsnEndpoints.AuthorizeUrl), location);

        var query = ParseQueryString(redirectUri.Query);

        if (query.TryGetValue("error", out var error) && !string.IsNullOrWhiteSpace(error))
        {
            query.TryGetValue("error_description", out var description);
            var detail = string.IsNullOrWhiteSpace(description) ? error : $"{error}: {description}";
            throw new PsnAuthenticationException(
                $"PSN authorization failed ({detail}). Your NPSSO cookie may be invalid or expired.",
                response.StatusCode,
                errorCode: error);
        }

        if (!query.TryGetValue("code", out var code) || string.IsNullOrWhiteSpace(code))
        {
            throw new PsnAuthenticationException(
                "Sony OAuth redirect did not include an authorization code. Your NPSSO cookie may be invalid or expired.",
                response.StatusCode);
        }

        return code;
    }

    /// <inheritdoc />
    public Task<PsnAuthTokens> ExchangeAccessCodeForTokensAsync(string accessCode, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessCode);

        var form = new Dictionary<string, string>
        {
            ["code"] = accessCode.Trim(),
            ["redirect_uri"] = PsnConstants.RedirectUri,
            ["grant_type"] = "authorization_code",
            ["token_format"] = "jwt"
        };

        return PostTokenRequestAsync(form, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PsnAuthTokens> AuthenticateWithNpssoAsync(string npsso, CancellationToken cancellationToken = default)
    {
        var code = await ExchangeNpssoForAccessCodeAsync(npsso, cancellationToken).ConfigureAwait(false);
        return await ExchangeAccessCodeForTokensAsync(code, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task<PsnAuthTokens> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

        var form = new Dictionary<string, string>
        {
            ["refresh_token"] = refreshToken.Trim(),
            ["grant_type"] = "refresh_token",
            ["token_format"] = "jwt",
            ["scope"] = PsnConstants.Scope
        };

        return PostTokenRequestAsync(form, cancellationToken);
    }

    private async Task<PsnAuthTokens> PostTokenRequestAsync(
        Dictionary<string, string> formFields,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, PsnEndpoints.TokenUrl)
        {
            Content = new FormUrlEncodedContent(formFields)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", PsnConstants.BasicAuthHeaderValue);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await PsnHttpHelper.EnsureSuccessOrThrowAsync(response, isAuthEndpoint: true, cancellationToken)
            .ConfigureAwait(false);

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var tokens = await JsonSerializer.DeserializeAsync<PsnAuthTokens>(stream, PsnJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);

        if (tokens is null || string.IsNullOrWhiteSpace(tokens.AccessToken))
        {
            throw new PsnAuthenticationException(
                "Sony OAuth token endpoint returned an invalid or empty token payload.",
                response.StatusCode);
        }

        tokens.ObtainedAt = DateTimeOffset.UtcNow;
        return tokens;
    }

    private static Dictionary<string, string> ParseQueryString(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(query))
        {
            return result;
        }

        var trimmed = query.TrimStart('?');
        foreach (var pair in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0].Replace('+', ' '));
            var value = parts.Length > 1
                ? Uri.UnescapeDataString(parts[1].Replace('+', ' '))
                : string.Empty;

            result[key] = value;
        }

        return result;
    }
}
