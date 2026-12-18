using Microsoft.Extensions.Options;
using PsnClient.Abstractions;
using PsnClient.Internal;
using PsnClient.Models.Auth;
using PsnClient.Models.Games;

namespace PsnClient.Services;

/// <summary>
/// Default implementation of <see cref="IPsnGameService"/> querying PSN's Game List v2 endpoint.
/// </summary>
public sealed class PsnGameService : IPsnGameService
{
    private const int MaxPageSize = 300;
    private readonly HttpClient _httpClient;
    private readonly PsnClientOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnGameService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for PSN API calls.</param>
    /// <param name="options">Optional client configuration options.</param>
    public PsnGameService(HttpClient httpClient, IOptions<PsnClientOptions>? options = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
        _options = options?.Value ?? new PsnClientOptions();
    }

    /// <inheritdoc />
    public Task<PlayedGamesResponse> GetPlayedGamesAsync(
        string accessToken,
        string accountId = "me",
        int limit = 100,
        int offset = 0,
        IEnumerable<string>? categories = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedAccountId = PsnHttpHelper.ValidateAccountId(accountId);

        if (limit is < 1 or > MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), limit, $"Limit must be between 1 and {MaxPageSize}.");
        }

        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(offset), offset, "Offset must be zero or greater.");
        }

        var url = $"{PsnEndpoints.PlayedGames(normalizedAccountId)}?limit={limit}&offset={offset}";
        if (categories is not null)
        {
            var categoryValues = categories
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => Uri.EscapeDataString(c.Trim()))
                .ToArray();

            if (categoryValues.Length > 0)
            {
                url += $"&categories={string.Join(",", categoryValues)}";
            }
        }

        return PsnHttpHelper.SendAuthenticatedGetAsync<PlayedGamesResponse>(
            _httpClient,
            url,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedGameTitle>> GetAllPlayedGamesAsync(
        string accessToken,
        string accountId = "me",
        IEnumerable<string>? categories = null,
        int pageSize = 200,
        CancellationToken cancellationToken = default)
    {
        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, $"Page size must be between 1 and {MaxPageSize}.");
        }

        var materializedCategories = categories?
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .ToArray();

        return PsnHttpHelper.FetchAllPagesAsync(
            pageSize,
            (limit, offset) => GetPlayedGamesAsync(accessToken, accountId, limit, offset, materializedCategories, cancellationToken),
            page => page.Titles,
            page => page.NextOffset,
            cancellationToken);
    }
}
