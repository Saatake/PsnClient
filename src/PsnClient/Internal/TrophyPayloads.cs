using System.Text.Json.Serialization;
using PsnClient.Models.Trophies;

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

internal sealed class TitleTrophyGroupsPayload
{
    [JsonPropertyName("trophySetVersion")]
    public string? TrophySetVersion { get; init; }

    [JsonPropertyName("trophyTitleName")]
    public string? TrophyTitleName { get; init; }

    [JsonPropertyName("trophyTitleDetail")]
    public string? TrophyTitleDetail { get; init; }

    [JsonPropertyName("trophyTitleIconUrl")]
    public string? TrophyTitleIconUrl { get; init; }

    [JsonPropertyName("trophyTitlePlatform")]
    public string? TrophyTitlePlatform { get; init; }

    [JsonPropertyName("definedTrophies")]
    public TrophyCounts? DefinedTrophies { get; init; }

    [JsonPropertyName("trophyGroups")]
    public IReadOnlyList<TitleTrophyGroupDefinitionPayload> TrophyGroups { get; init; } =
        Array.Empty<TitleTrophyGroupDefinitionPayload>();
}

internal sealed class TitleTrophyGroupDefinitionPayload
{
    [JsonPropertyName("trophyGroupId")]
    public string? TrophyGroupId { get; init; }

    [JsonPropertyName("trophyGroupName")]
    public string? TrophyGroupName { get; init; }

    [JsonPropertyName("trophyGroupDetail")]
    public string? TrophyGroupDetail { get; init; }

    [JsonPropertyName("trophyGroupIconUrl")]
    public string? TrophyGroupIconUrl { get; init; }

    [JsonPropertyName("definedTrophies")]
    public TrophyCounts? DefinedTrophies { get; init; }
}

internal sealed class UserTitleTrophyGroupsPayload
{
    [JsonPropertyName("trophySetVersion")]
    public string? TrophySetVersion { get; init; }

    [JsonPropertyName("hiddenFlag")]
    public bool? HiddenFlag { get; init; }

    [JsonPropertyName("progress")]
    public int? Progress { get; init; }

    [JsonPropertyName("earnedTrophies")]
    public TrophyCounts? EarnedTrophies { get; init; }

    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonPropertyName("trophyGroups")]
    public IReadOnlyList<UserTrophyGroupProgressPayload> TrophyGroups { get; init; } =
        Array.Empty<UserTrophyGroupProgressPayload>();
}

internal sealed class UserTrophyGroupProgressPayload
{
    [JsonPropertyName("trophyGroupId")]
    public string? TrophyGroupId { get; init; }

    [JsonPropertyName("progress")]
    public int? Progress { get; init; }

    [JsonPropertyName("earnedTrophies")]
    public TrophyCounts? EarnedTrophies { get; init; }

    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }
}
