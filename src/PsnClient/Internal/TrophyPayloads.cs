using System.Text.Json.Serialization;

namespace PsnClient.Internal;

internal sealed class TitleTrophiesPagePayload
{
    [JsonPropertyName("trophies")]
    public IReadOnlyList<TitleTrophyDefinitionPayload> Trophies { get; init; } =
        Array.Empty<TitleTrophyDefinitionPayload>();

    [JsonPropertyName("nextOffset")]
    public int? NextOffset { get; init; }

    [JsonPropertyName("totalItemCount")]
    public int TotalItemCount { get; init; }
}

internal sealed class TitleTrophyDefinitionPayload
{
    [JsonPropertyName("trophyId")]
    public int TrophyId { get; init; }

    [JsonPropertyName("trophyHidden")]
    public bool TrophyHidden { get; init; }

    [JsonPropertyName("trophyType")]
    public string? TrophyType { get; init; }

    [JsonPropertyName("trophyName")]
    public string? TrophyName { get; init; }

    [JsonPropertyName("trophyDetail")]
    public string? TrophyDetail { get; init; }

    [JsonPropertyName("trophyIconUrl")]
    public string? TrophyIconUrl { get; init; }

    [JsonPropertyName("trophyGroupId")]
    public string? TrophyGroupId { get; init; }

    [JsonPropertyName("trophyProgressTargetValue")]
    public string? TrophyProgressTargetValue { get; init; }
}

internal sealed class UserEarnedTrophiesPagePayload
{
    [JsonPropertyName("trophies")]
    public IReadOnlyList<UserEarnedTrophyPayload> Trophies { get; init; } =
        Array.Empty<UserEarnedTrophyPayload>();

    [JsonPropertyName("nextOffset")]
    public int? NextOffset { get; init; }

    [JsonPropertyName("totalItemCount")]
    public int TotalItemCount { get; init; }
}

internal sealed class UserEarnedTrophyPayload
{
    [JsonPropertyName("trophyId")]
    public int TrophyId { get; init; }

    [JsonPropertyName("earned")]
    public bool Earned { get; init; }

    [JsonPropertyName("earnedDateTime")]
    public DateTimeOffset? EarnedDateTime { get; init; }

    [JsonPropertyName("trophyRare")]
    public int? TrophyRare { get; init; }

    [JsonPropertyName("trophyEarnedRate")]
    public string? TrophyEarnedRate { get; init; }

    [JsonPropertyName("progress")]
    public string? Progress { get; init; }

    [JsonPropertyName("progressRate")]
    public int? ProgressRate { get; init; }
}
