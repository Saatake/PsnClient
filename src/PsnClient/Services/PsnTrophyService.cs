using Microsoft.Extensions.Options;
using PsnClient.Abstractions;
using PsnClient.Internal;
using PsnClient.Models.Auth;
using PsnClient.Models.Trophies;

namespace PsnClient.Services;

/// <summary>
/// Default implementation of <see cref="IPsnTrophyService"/> querying PSN's Trophy v1 endpoints.
/// </summary>
public sealed class PsnTrophyService : IPsnTrophyService
{
    private const int MaxPageSize = 800;
    private readonly HttpClient _httpClient;
    private readonly PsnClientOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="PsnTrophyService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for PSN API calls.</param>
    /// <param name="options">Optional client configuration options.</param>
    public PsnTrophyService(HttpClient httpClient, IOptions<PsnClientOptions>? options = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
        _options = options?.Value ?? new PsnClientOptions();
    }

    /// <inheritdoc />
    public Task<UserTrophySummary> GetTrophySummaryAsync(
        string accessToken,
        string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        var normalizedAccountId = PsnHttpHelper.ValidateAccountId(accountId);
        var url = PsnEndpoints.TrophySummary(normalizedAccountId);

        return PsnHttpHelper.SendAuthenticatedGetAsync<UserTrophySummary>(
            _httpClient,
            url,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<TrophyTitlesResponse> GetTrophyTitlesAsync(
        string accessToken,
        string accountId = "me",
        int limit = 100,
        int offset = 0,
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

        var url = $"{PsnEndpoints.TrophyTitles(normalizedAccountId)}?limit={limit}&offset={offset}";

        return PsnHttpHelper.SendAuthenticatedGetAsync<TrophyTitlesResponse>(
            _httpClient,
            url,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TrophyTitle>> GetAllTrophyTitlesAsync(
        string accessToken,
        string accountId = "me",
        int pageSize = 200,
        CancellationToken cancellationToken = default)
    {
        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, $"Page size must be between 1 and {MaxPageSize}.");
        }

        return PsnHttpHelper.FetchAllPagesAsync(
            pageSize,
            (limit, offset) => GetTrophyTitlesAsync(accessToken, accountId, limit, offset, cancellationToken),
            page => page.TrophyTitles,
            page => page.NextOffset,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrophyTitle>> GetPlatinumTitlesAsync(
        string accessToken,
        string accountId = "me",
        int pageSize = 200,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        var normalizedAccountId = PsnHttpHelper.ValidateAccountId(accountId);

        var allTitles = await GetAllTrophyTitlesAsync(accessToken, normalizedAccountId, pageSize, cancellationToken)
            .ConfigureAwait(false);

        return allTitles
            .Where(t => t.EarnedTrophies.Platinum > 0)
            .ToArray();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<GameTrophy>> GetGameTrophiesAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        string accountId = "me",
        string trophyGroupId = "all",
        string? trophyType = null,
        bool? earned = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(npCommunicationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(trophyGroupId);
        var normalizedAccountId = PsnHttpHelper.ValidateAccountId(accountId);

        string? normalizedTrophyType = null;
        if (!string.IsNullOrWhiteSpace(trophyType))
        {
            normalizedTrophyType = trophyType.Trim();
            if (!PsnTrophyTypes.IsValid(normalizedTrophyType))
            {
                throw new ArgumentException(
                    $"Invalid trophyType '{trophyType}'. Expected one of: bronze, silver, gold, platinum.",
                    nameof(trophyType));
            }
        }

        var normalizedCommId = npCommunicationId.Trim();
        var normalizedGroupId = trophyGroupId.Trim();

        var definitionsBaseUrl = PsnEndpoints.TitleTrophies(normalizedCommId, normalizedGroupId);
        var userEarnedBaseUrl = PsnEndpoints.UserTitleTrophies(normalizedAccountId, normalizedCommId, normalizedGroupId);

        // Fetch definitions and user-earned status sequentially to avoid rate-limit spikes and keep HTTP calls predictable.
        var definitions = await PsnHttpHelper.FetchAllPagesAsync(
            MaxPageSize,
            (limit, offset) => PsnHttpHelper.SendAuthenticatedGetAsync<TitleTrophiesPagePayload>(
                _httpClient,
                BuildTitleTrophiesUrl(definitionsBaseUrl, limit, offset, npServiceName),
                accessToken,
                _options.AcceptLanguage,
                cancellationToken),
            page => page.Trophies,
            page => page.NextOffset,
            cancellationToken).ConfigureAwait(false);

        var userTrophies = await PsnHttpHelper.FetchAllPagesAsync(
            MaxPageSize,
            (limit, offset) => PsnHttpHelper.SendAuthenticatedGetAsync<UserEarnedTrophiesPagePayload>(
                _httpClient,
                BuildTitleTrophiesUrl(userEarnedBaseUrl, limit, offset, npServiceName),
                accessToken,
                _options.AcceptLanguage,
                cancellationToken),
            page => page.Trophies,
            page => page.NextOffset,
            cancellationToken).ConfigureAwait(false);

        var earnedById = new Dictionary<int, UserEarnedTrophyPayload>(userTrophies.Count);
        foreach (var item in userTrophies)
        {
            earnedById[item.TrophyId] = item;
        }

        var merged = new List<GameTrophy>(definitions.Count);
        foreach (var def in definitions)
        {
            earnedById.TryGetValue(def.TrophyId, out var userTrophy);

            var trophy = new GameTrophy
            {
                TrophyId = def.TrophyId,
                TrophyType = def.TrophyType ?? string.Empty,
                TrophyHidden = def.TrophyHidden,
                TrophyName = def.TrophyName,
                TrophyDetail = def.TrophyDetail,
                TrophyIconUrl = def.TrophyIconUrl,
                TrophyGroupId = def.TrophyGroupId,
                TrophyProgressTargetValue = def.TrophyProgressTargetValue,
                Earned = userTrophy?.Earned ?? false,
                EarnedDateTime = userTrophy?.EarnedDateTime,
                TrophyRare = userTrophy?.TrophyRare,
                TrophyEarnedRate = userTrophy?.TrophyEarnedRate,
                Progress = userTrophy?.Progress,
                ProgressRate = userTrophy?.ProgressRate
            };

            if (normalizedTrophyType is not null &&
                !string.Equals(trophy.TrophyType, normalizedTrophyType, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (earned.HasValue && trophy.Earned != earned.Value)
            {
                continue;
            }

            merged.Add(trophy);
        }

        merged.Sort((a, b) => a.TrophyId.CompareTo(b.TrophyId));
        return merged;
    }

    /// <inheritdoc />
    public async Task<TitleTrophyGroupsResponse> GetTitleTrophyGroupsAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(npCommunicationId);

        var normalizedCommId = npCommunicationId.Trim();
        var url = AppendNpServiceName(PsnEndpoints.TitleTrophyGroups(normalizedCommId), npServiceName);

        var payload = await PsnHttpHelper.SendAuthenticatedGetAsync<TitleTrophyGroupsPayload>(
            _httpClient,
            url,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken).ConfigureAwait(false);

        var groups = payload.TrophyGroups
            .Select(g => new TrophyGroup
            {
                TrophyGroupId = g.TrophyGroupId?.Trim() ?? string.Empty,
                TrophyGroupName = g.TrophyGroupName,
                TrophyGroupDetail = g.TrophyGroupDetail,
                TrophyGroupIconUrl = g.TrophyGroupIconUrl,
                DefinedTrophies = g.DefinedTrophies ?? new TrophyCounts()
            })
            .ToArray();

        return new TitleTrophyGroupsResponse
        {
            TrophySetVersion = payload.TrophySetVersion,
            TrophyTitleName = payload.TrophyTitleName,
            TrophyTitleDetail = payload.TrophyTitleDetail,
            TrophyTitleIconUrl = payload.TrophyTitleIconUrl,
            TrophyTitlePlatform = payload.TrophyTitlePlatform,
            DefinedTrophies = payload.DefinedTrophies ?? new TrophyCounts(),
            TrophyGroups = groups
        };
    }

    /// <inheritdoc />
    public async Task<TitleTrophyGroupsResponse> GetGameTrophyGroupsAsync(
        string accessToken,
        string npCommunicationId,
        string? npServiceName = "trophy2",
        string accountId = "me",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(npCommunicationId);
        var normalizedAccountId = PsnHttpHelper.ValidateAccountId(accountId);
        var normalizedCommId = npCommunicationId.Trim();

        var definitionsUrl = AppendNpServiceName(PsnEndpoints.TitleTrophyGroups(normalizedCommId), npServiceName);
        var userGroupsUrl = AppendNpServiceName(PsnEndpoints.UserTitleTrophyGroups(normalizedAccountId, normalizedCommId), npServiceName);

        var definitions = await PsnHttpHelper.SendAuthenticatedGetAsync<TitleTrophyGroupsPayload>(
            _httpClient,
            definitionsUrl,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken).ConfigureAwait(false);

        var userProgress = await PsnHttpHelper.SendAuthenticatedGetAsync<UserTitleTrophyGroupsPayload>(
            _httpClient,
            userGroupsUrl,
            accessToken,
            _options.AcceptLanguage,
            cancellationToken).ConfigureAwait(false);

        var progressByGroupId = new Dictionary<string, UserTrophyGroupProgressPayload>(
            userProgress.TrophyGroups.Count,
            StringComparer.OrdinalIgnoreCase);

        foreach (var group in userProgress.TrophyGroups)
        {
            if (!string.IsNullOrWhiteSpace(group.TrophyGroupId))
            {
                progressByGroupId[group.TrophyGroupId.Trim()] = group;
            }
        }

        var mergedGroups = new List<TrophyGroup>(definitions.TrophyGroups.Count);
        foreach (var def in definitions.TrophyGroups)
        {
            var groupId = def.TrophyGroupId?.Trim() ?? string.Empty;
            progressByGroupId.TryGetValue(groupId, out var userGroup);

            mergedGroups.Add(new TrophyGroup
            {
                TrophyGroupId = groupId,
                TrophyGroupName = def.TrophyGroupName,
                TrophyGroupDetail = def.TrophyGroupDetail,
                TrophyGroupIconUrl = def.TrophyGroupIconUrl,
                DefinedTrophies = def.DefinedTrophies ?? new TrophyCounts(),
                Progress = userGroup?.Progress,
                EarnedTrophies = userGroup?.EarnedTrophies,
                LastUpdatedDateTime = userGroup?.LastUpdatedDateTime
            });
        }

        return new TitleTrophyGroupsResponse
        {
            TrophySetVersion = definitions.TrophySetVersion ?? userProgress.TrophySetVersion,
            TrophyTitleName = definitions.TrophyTitleName,
            TrophyTitleDetail = definitions.TrophyTitleDetail,
            TrophyTitleIconUrl = definitions.TrophyTitleIconUrl,
            TrophyTitlePlatform = definitions.TrophyTitlePlatform,
            DefinedTrophies = definitions.DefinedTrophies ?? new TrophyCounts(),
            HiddenFlag = userProgress.HiddenFlag,
            Progress = userProgress.Progress,
            EarnedTrophies = userProgress.EarnedTrophies,
            LastUpdatedDateTime = userProgress.LastUpdatedDateTime,
            TrophyGroups = mergedGroups
        };
    }

    private static string BuildTitleTrophiesUrl(string baseUrl, int limit, int offset, string? npServiceName)
    {
        var url = $"{baseUrl}?limit={limit}&offset={offset}";
        if (!string.IsNullOrWhiteSpace(npServiceName))
        {
            url += $"&npServiceName={Uri.EscapeDataString(npServiceName.Trim())}";
        }

        return url;
    }

    private static string AppendNpServiceName(string baseUrl, string? npServiceName)
    {
        if (string.IsNullOrWhiteSpace(npServiceName))
        {
            return baseUrl;
        }

        return $"{baseUrl}?npServiceName={Uri.EscapeDataString(npServiceName.Trim())}";
    }
}
