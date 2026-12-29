using System.Net;
using Microsoft.Extensions.Options;
using PsnClient.Abstractions;
using PsnClient.Exceptions;
using PsnClient.Internal;
using PsnClient.Models.Auth;
using PsnClient.Models.Profile;

namespace PsnClient.Services;

/// <summary>
/// Default implementation of <see cref="IPsnProfileService"/> querying PSN's user profile endpoint.
/// </summary>
public sealed class PsnProfileService : IPsnProfileService
{
    private readonly HttpClient _httpClient;
    private readonly IPsnTrophyService _trophyService;
    private readonly PsnClientOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnProfileService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for PSN API calls.</param>
    /// <param name="trophyService">The trophy service used to resolve the numeric account ID when <c>me</c> is supplied.</param>
    /// <param name="options">Optional client configuration options.</param>
    public PsnProfileService(
        HttpClient httpClient,
        IPsnTrophyService trophyService,
        IOptions<PsnClientOptions>? options = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(trophyService);
        _httpClient = httpClient;
        _trophyService = trophyService;
        _options = options?.Value ?? new PsnClientOptions();
    }

    /// <inheritdoc />
    public async Task<UserProfile> GetProfileAsync(
        string accessToken,
        string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        var resolvedAccountId = PsnHttpHelper.ValidateAccountId(accountId);

        // Sony's internal userProfile endpoint expects a numeric accountId; resolve "me" via trophySummary first.
        if (resolvedAccountId.Equals("me", StringComparison.OrdinalIgnoreCase))
        {
            var summary = await _trophyService.GetTrophySummaryAsync(accessToken, "me", cancellationToken)
                .ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(summary.AccountId))
            {
                throw new PsnApiException("Could not resolve the numeric PSN accountId from trophySummary for 'me'.");
            }

            resolvedAccountId = summary.AccountId.Trim();
        }

        var url = PsnEndpoints.UserProfile(resolvedAccountId);
        var profile = await PsnHttpHelper.SendAuthenticatedGetAsync<UserProfile>(
            _httpClient,
            url,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken).ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(profile.AccountId))
        {
            profile.AccountId = resolvedAccountId;
        }

        return profile;
    }

    /// <inheritdoc />
    public async Task<string?> GetAccountIdByOnlineIdAsync(
        string accessToken,
        string onlineId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(onlineId);

        var normalizedOnlineId = onlineId.Trim();
        var requestPayload = new UniversalSearchRequest
        {
            SearchTerm = normalizedOnlineId,
            DomainRequests =
            [
                new UniversalSearchDomainRequest { Domain = "SocialAllAccounts" }
            ]
        };

        var searchResponse = await PsnHttpHelper.SendAuthenticatedPostJsonAsync<UniversalSearchResponse>(
            _httpClient,
            PsnEndpoints.UniversalSearchUrl,
            accessToken,
            requestPayload,
            _options.AcceptLanguage,
            cancellationToken).ConfigureAwait(false);

        foreach (var domain in searchResponse.DomainResponses)
        {
            foreach (var result in domain.Results)
            {
                var metadata = result.SocialMetadata;
                if (metadata is not null &&
                    !string.IsNullOrWhiteSpace(metadata.AccountId) &&
                    string.Equals(metadata.OnlineId, normalizedOnlineId, StringComparison.OrdinalIgnoreCase))
                {
                    return metadata.AccountId.Trim();
                }
            }
        }

        return null;
    }

    /// <inheritdoc />
    public async Task<UserProfile> GetProfileByOnlineIdAsync(
        string accessToken,
        string onlineId,
        CancellationToken cancellationToken = default)
    {
        var accountId = await GetAccountIdByOnlineIdAsync(accessToken, onlineId, cancellationToken)
            .ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(accountId))
        {
            throw new PsnApiException(
                $"PSN account with Online ID '{onlineId.Trim()}' was not found.",
                HttpStatusCode.NotFound);
        }

        return await GetProfileAsync(accessToken, accountId, cancellationToken).ConfigureAwait(false);
    }
}
