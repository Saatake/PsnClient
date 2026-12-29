using System.Text.Json.Serialization;

namespace PsnClient.Internal;

internal sealed class UniversalSearchRequest
{
    [JsonPropertyName("searchTerm")]
    public string SearchTerm { get; init; } = string.Empty;

    [JsonPropertyName("domainRequests")]
    public IReadOnlyList<UniversalSearchDomainRequest> DomainRequests { get; init; } =
        Array.Empty<UniversalSearchDomainRequest>();
}

internal sealed class UniversalSearchDomainRequest
{
    [JsonPropertyName("domain")]
    public string Domain { get; init; } = string.Empty;
}

internal sealed class UniversalSearchResponse
{
    [JsonPropertyName("domainResponses")]
    public IReadOnlyList<UniversalSearchDomainResponse> DomainResponses { get; init; } =
        Array.Empty<UniversalSearchDomainResponse>();
}

internal sealed class UniversalSearchDomainResponse
{
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    [JsonPropertyName("results")]
    public IReadOnlyList<UniversalSearchResultItem> Results { get; init; } =
        Array.Empty<UniversalSearchResultItem>();
}

internal sealed class UniversalSearchResultItem
{
    [JsonPropertyName("socialMetadata")]
    public UniversalSearchSocialMetadata? SocialMetadata { get; init; }
}

internal sealed class UniversalSearchSocialMetadata
{
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonPropertyName("onlineId")]
    public string? OnlineId { get; init; }
}
