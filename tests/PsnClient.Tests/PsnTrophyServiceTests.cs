using System.Net;
using PsnClient.Exceptions;
using PsnClient.Models.Trophies;
using PsnClient.Services;
using PsnClient.Tests.Helpers;

namespace PsnClient.Tests;

public sealed class PsnTrophyServiceTests
{
    [Fact]
    public async Task GetTrophySummaryAsync_StringEncodedNumbers_ParsesSuccessfully()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "accountId": "1234567890123456789",
              "trophyLevel": "437",
              "trophyPoint": 200430,
              "trophyLevelBasePoint": 199890,
              "trophyLevelNextPoint": 201240,
              "progress": 40,
              "tier": 5,
              "earnedTrophies": {
                "bronze": 6212,
                "silver": 1450,
                "gold": 525,
                "platinum": 55
              }
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var summary = await service.GetTrophySummaryAsync("token-123");

        Assert.Equal("1234567890123456789", summary.AccountId);
        Assert.Equal(437, summary.TrophyLevel);
        Assert.Equal(40, summary.Progress);
        Assert.Equal(55, summary.EarnedTrophies.Platinum);
        Assert.Equal(8242, summary.EarnedTrophies.Total);
    }

    [Fact]
    public async Task GetAllTrophyTitlesAsync_MultiplePages_AggregatesAllTitles()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophyTitles": [
                {
                  "npServiceName": "trophy2",
                  "npCommunicationId": "NPWR10001_00",
                  "trophyTitleName": "Astro Bot",
                  "trophyTitlePlatform": "PS5",
                  "progress": 100,
                  "definedTrophies": { "bronze": 24, "silver": 17, "gold": 2, "platinum": 1 },
                  "earnedTrophies": { "bronze": 24, "silver": 17, "gold": 2, "platinum": 1 }
                }
              ],
              "totalItemCount": 2,
              "nextOffset": 1
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophyTitles": [
                {
                  "npServiceName": "trophy",
                  "npCommunicationId": "NPWR10002_00",
                  "trophyTitleName": "Bloodborne",
                  "trophyTitlePlatform": "PS4",
                  "progress": 85,
                  "definedTrophies": { "bronze": 20, "silver": 7, "gold": 6, "platinum": 1 },
                  "earnedTrophies": { "bronze": 19, "silver": 6, "gold": 5, "platinum": 0 }
                }
              ],
              "totalItemCount": 2,
              "nextOffset": null
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var titles = await service.GetAllTrophyTitlesAsync("token-123", pageSize: 1);

        Assert.Equal(2, titles.Count);
        Assert.Equal("Astro Bot", titles[0].TrophyTitleName);
        Assert.Equal(1, titles[0].EarnedTrophies.Platinum);
        Assert.Equal("Bloodborne", titles[1].TrophyTitleName);
        Assert.Equal(85, titles[1].Progress);
    }

    [Fact]
    public async Task GetPlatinumTitlesAsync_MultiplePages_ReturnsOnlyTitlesWithEarnedPlatinum()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophyTitles": [
                {
                  "npServiceName": "trophy2",
                  "npCommunicationId": "NPWR10001_00",
                  "trophyTitleName": "Astro Bot",
                  "progress": 100,
                  "definedTrophies": { "bronze": 24, "silver": 17, "gold": 2, "platinum": 1 },
                  "earnedTrophies": { "bronze": 24, "silver": 17, "gold": 2, "platinum": 1 }
                },
                {
                  "npServiceName": "trophy",
                  "npCommunicationId": "NPWR10002_00",
                  "trophyTitleName": "Bloodborne",
                  "progress": 85,
                  "definedTrophies": { "bronze": 20, "silver": 7, "gold": 6, "platinum": 1 },
                  "earnedTrophies": { "bronze": 19, "silver": 6, "gold": 5, "platinum": 0 }
                }
              ],
              "totalItemCount": 4,
              "nextOffset": 2
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophyTitles": [
                {
                  "npServiceName": "trophy",
                  "npCommunicationId": "NPWR10003_00",
                  "trophyTitleName": "Indie Without Platinum",
                  "progress": 100,
                  "definedTrophies": { "bronze": 10, "silver": 2, "gold": 1, "platinum": 0 },
                  "earnedTrophies": { "bronze": 10, "silver": 2, "gold": 1, "platinum": 0 }
                },
                {
                  "npServiceName": "trophy2",
                  "npCommunicationId": "NPWR10004_00",
                  "trophyTitleName": "Elden Ring",
                  "progress": 100,
                  "definedTrophies": { "bronze": 24, "silver": 14, "gold": 3, "platinum": 1 },
                  "earnedTrophies": { "bronze": 24, "silver": 14, "gold": 3, "platinum": 1 }
                }
              ],
              "totalItemCount": 4,
              "nextOffset": null
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var platinums = await service.GetPlatinumTitlesAsync("token-123", pageSize: 2);

        Assert.Equal(2, platinums.Count);
        Assert.Equal(["Astro Bot", "Elden Ring"], platinums.Select(t => t.TrophyTitleName).ToArray());
    }

    [Fact]
    public async Task GetPlatinumTitlesAsync_NoPlatinums_ReturnsEmptyList()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophyTitles": [
                {
                  "npServiceName": "trophy2",
                  "npCommunicationId": "NPWR10005_00",
                  "trophyTitleName": "Unfinished Game",
                  "progress": 42,
                  "definedTrophies": { "bronze": 20, "silver": 5, "gold": 2, "platinum": 1 },
                  "earnedTrophies": { "bronze": 10, "silver": 1, "gold": 0, "platinum": 0 }
                }
              ],
              "totalItemCount": 1,
              "nextOffset": null
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var platinums = await service.GetPlatinumTitlesAsync("token-123");

        Assert.Empty(platinums);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(801)]
    public async Task GetPlatinumTitlesAsync_InvalidPageSize_ThrowsArgumentOutOfRangeException(int invalidPageSize)
    {
        var service = new PsnTrophyService(new HttpClient(new MockHttpMessageHandler()));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetPlatinumTitlesAsync("token-123", pageSize: invalidPageSize));
    }

    [Theory]
    [InlineData(" ", "me")]
    [InlineData("token-123", " ")]
    public async Task GetPlatinumTitlesAsync_BlankArguments_ThrowsArgumentException(string accessToken, string accountId)
    {
        var service = new PsnTrophyService(new HttpClient(new MockHttpMessageHandler()));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetPlatinumTitlesAsync(accessToken, accountId));
    }

    [Fact]
    public async Task GetGameTrophiesAsync_ValidTitleAndUserResponses_MergesByTrophyIdSortedAndParsesRarity()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                {
                  "trophyId": 2,
                  "trophyHidden": false,
                  "trophyType": "bronze",
                  "trophyName": "First Steps",
                  "trophyDetail": "Finish the tutorial",
                  "trophyIconUrl": "https://img/2.png",
                  "trophyGroupId": "default"
                },
                {
                  "trophyId": 0,
                  "trophyHidden": false,
                  "trophyType": "platinum",
                  "trophyName": "Master of All",
                  "trophyDetail": "Unlock all trophies",
                  "trophyIconUrl": "https://img/0.png",
                  "trophyGroupId": "default"
                },
                {
                  "trophyId": 1,
                  "trophyHidden": false,
                  "trophyType": "gold",
                  "trophyName": "Champion",
                  "trophyDetail": "Defeat the final boss",
                  "trophyIconUrl": "https://img/1.png",
                  "trophyGroupId": "default",
                  "trophyProgressTargetValue": "10"
                }
              ],
              "totalItemCount": 3,
              "nextOffset": null
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                {
                  "trophyId": 0,
                  "earned": false,
                  "trophyRare": 0,
                  "trophyEarnedRate": "4.2"
                },
                {
                  "trophyId": 1,
                  "earned": false,
                  "trophyRare": 1,
                  "trophyEarnedRate": "12.5",
                  "progress": "7",
                  "progressRate": 70
                },
                {
                  "trophyId": 2,
                  "earned": true,
                  "earnedDateTime": "2026-11-20T18:00:00Z",
                  "trophyRare": 3,
                  "trophyEarnedRate": "91.8"
                }
              ],
              "totalItemCount": 3,
              "nextOffset": null
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var trophies = await service.GetGameTrophiesAsync("token-123", "NPWR20188_00");

        Assert.Equal(3, trophies.Count);
        Assert.Equal([0, 1, 2], trophies.Select(t => t.TrophyId).ToArray());

        Assert.Equal(PsnTrophyTypes.Platinum, trophies[0].TrophyType);
        Assert.Equal("Master of All", trophies[0].TrophyName);
        Assert.False(trophies[0].Earned);
        Assert.Equal(0, trophies[0].TrophyRare);
        Assert.Equal(4.2, trophies[0].EarnedRatePercent);

        Assert.Equal("10", trophies[1].TrophyProgressTargetValue);
        Assert.Equal("7", trophies[1].Progress);
        Assert.Equal(70, trophies[1].ProgressRate);

        Assert.True(trophies[2].Earned);
        Assert.Equal(DateTimeOffset.Parse("2026-11-20T18:00:00Z"), trophies[2].EarnedDateTime);
        Assert.Equal(91.8, trophies[2].EarnedRatePercent);
    }

    [Fact]
    public async Task GetGameTrophiesAsync_ServiceNameAndGroupId_BuildsExpectedUrls()
    {
        var handler = new MockHttpMessageHandler();
        // PS4 ("trophy", group "default")
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(HttpStatusCode.OK, """{"trophies":[],"totalItemCount":0}"""));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(HttpStatusCode.OK, """{"trophies":[],"totalItemCount":0}"""));
        // PS5 (null npServiceName -> omitted, group "all")
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(HttpStatusCode.OK, """{"trophies":[],"totalItemCount":0}"""));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(HttpStatusCode.OK, """{"trophies":[],"totalItemCount":0}"""));

        var service = new PsnTrophyService(new HttpClient(handler));

        await service.GetGameTrophiesAsync("token-123", "NPWR10002_00", npServiceName: "trophy", accountId: "me", trophyGroupId: "default");
        await service.GetGameTrophiesAsync("token-123", "NPWR20002_00", npServiceName: null, accountId: "999", trophyGroupId: "all");

        Assert.Equal(4, handler.RecordedRequests.Count);
        Assert.Contains("/npCommunicationIds/NPWR10002_00/trophyGroups/default/trophies", handler.RecordedRequests[0].RequestUri!.AbsolutePath);
        Assert.Contains("npServiceName=trophy", handler.RecordedRequests[0].RequestUri!.Query);
        Assert.Contains("/users/me/npCommunicationIds/NPWR10002_00/trophyGroups/default/trophies", handler.RecordedRequests[1].RequestUri!.AbsolutePath);
        Assert.Contains("npServiceName=trophy", handler.RecordedRequests[1].RequestUri!.Query);

        Assert.Contains("/npCommunicationIds/NPWR20002_00/trophyGroups/all/trophies", handler.RecordedRequests[2].RequestUri!.AbsolutePath);
        Assert.DoesNotContain("npServiceName", handler.RecordedRequests[2].RequestUri!.Query);
        Assert.Contains("/users/999/npCommunicationIds/NPWR20002_00/trophyGroups/all/trophies", handler.RecordedRequests[3].RequestUri!.AbsolutePath);
        Assert.DoesNotContain("npServiceName", handler.RecordedRequests[3].RequestUri!.Query);
    }

    [Theory]
    [InlineData("PLATINUM", null, new[] { 0 })]
    [InlineData("gold", null, new[] { 1, 2 })]
    [InlineData(null, true, new[] { 2, 3 })]
    [InlineData(null, false, new[] { 0, 1 })]
    [InlineData("gold", false, new[] { 1 })]
    public async Task GetGameTrophiesAsync_FiltersByTypeAndEarned_ReturnsExpectedSubset(
        string? trophyType,
        bool? earned,
        int[] expectedIds)
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 0, "trophyType": "platinum", "trophyName": "Plat" },
                { "trophyId": 1, "trophyType": "gold", "trophyName": "Gold Locked" },
                { "trophyId": 2, "trophyType": "gold", "trophyName": "Gold Earned" },
                { "trophyId": 3, "trophyType": "bronze", "trophyName": "Bronze Earned" }
              ],
              "totalItemCount": 4
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 0, "earned": false },
                { "trophyId": 1, "earned": false },
                { "trophyId": 2, "earned": true },
                { "trophyId": 3, "earned": true }
              ],
              "totalItemCount": 4
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var result = await service.GetGameTrophiesAsync(
            "token-123",
            "NPWR20188_00",
            trophyType: trophyType,
            earned: earned);

        Assert.Equal(expectedIds, result.Select(t => t.TrophyId).ToArray());
    }

    [Fact]
    public async Task GetGameTrophiesAsync_InvalidTrophyType_ThrowsArgumentExceptionWithoutHttpCalls()
    {
        var handler = new MockHttpMessageHandler();
        var service = new PsnTrophyService(new HttpClient(handler));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetGameTrophiesAsync("token-123", "NPWR20188_00", trophyType: "diamond"));

        Assert.Empty(handler.RecordedRequests);
    }

    [Fact]
    public async Task GetGameTrophiesAsync_MismatchedHiddenDuplicateAndMalformedRates_HandlesSafely()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                {
                  "trophyId": 1,
                  "trophyHidden": true,
                  "trophyType": "silver",
                  "trophyName": null,
                  "trophyDetail": null
                },
                {
                  "trophyId": 2,
                  "trophyHidden": false,
                  "trophyType": "bronze",
                  "trophyName": "Unsynced DLC Trophy"
                },
                {
                  "trophyId": 3,
                  "trophyHidden": false,
                  "trophyType": "gold",
                  "trophyName": "Duplicate Safe"
                }
              ],
              "totalItemCount": 3
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 1, "earned": false, "trophyEarnedRate": "N/A" },
                { "trophyId": 3, "earned": true, "trophyEarnedRate": "" },
                { "trophyId": 3, "earned": true, "trophyEarnedRate": "15.2" },
                { "trophyId": 999, "earned": true, "trophyEarnedRate": "50.0" }
              ],
              "totalItemCount": 4
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var result = await service.GetGameTrophiesAsync("token-123", "NPWR20188_00");

        Assert.Equal(3, result.Count);

        // Hidden unearned trophy with malformed "N/A" rate
        Assert.Equal(1, result[0].TrophyId);
        Assert.True(result[0].TrophyHidden);
        Assert.Null(result[0].TrophyName);
        Assert.False(result[0].Earned);
        Assert.Null(result[0].EarnedRatePercent);

        // Definition missing from user-earned list
        Assert.Equal(2, result[1].TrophyId);
        Assert.False(result[1].Earned);
        Assert.Null(result[1].EarnedDateTime);
        Assert.Null(result[1].EarnedRatePercent);

        // Duplicate trophyId in user-earned list did not throw; orphan 999 ignored
        Assert.Equal(3, result[2].TrophyId);
        Assert.True(result[2].Earned);
    }

    [Fact]
    public async Task GetGameTrophiesAsync_MultiPageResponses_PaginatesBothEndpointsBeforeMerging()
    {
        var handler = new MockHttpMessageHandler();
        // Definitions page 1 & page 2
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 0, "trophyType": "platinum", "trophyName": "T0" },
                { "trophyId": 1, "trophyType": "gold", "trophyName": "T1" }
              ],
              "nextOffset": 2,
              "totalItemCount": 3
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 2, "trophyType": "bronze", "trophyName": "T2" }
              ],
              "nextOffset": null,
              "totalItemCount": 3
            }
            """));
        // User earned page 1 & page 2
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 0, "earned": false, "trophyEarnedRate": "2.1" },
                { "trophyId": 1, "earned": true, "trophyEarnedRate": "15.0" }
              ],
              "nextOffset": 2,
              "totalItemCount": 3
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophies": [
                { "trophyId": 2, "earned": true, "trophyEarnedRate": "88.0" }
              ],
              "nextOffset": null,
              "totalItemCount": 3
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var result = await service.GetGameTrophiesAsync("token-123", "NPWR20188_00");

        Assert.Equal(3, result.Count);
        Assert.Equal(4, handler.RecordedRequests.Count);
        Assert.False(result[0].Earned);
        Assert.True(result[1].Earned);
        Assert.True(result[2].Earned);
        Assert.Equal(88.0, result[2].EarnedRatePercent);
    }

    [Theory]
    [InlineData(" ", "NPWR20188_00", "me", "all")]
    [InlineData("token-123", " ", "me", "all")]
    [InlineData("token-123", "NPWR20188_00", " ", "all")]
    [InlineData("token-123", "NPWR20188_00", "me", " ")]
    public async Task GetGameTrophiesAsync_BlankRequiredArguments_ThrowsArgumentException(
        string accessToken,
        string npCommunicationId,
        string accountId,
        string trophyGroupId)
    {
        var service = new PsnTrophyService(new HttpClient(new MockHttpMessageHandler()));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetGameTrophiesAsync(accessToken, npCommunicationId, accountId: accountId, trophyGroupId: trophyGroupId));
    }

    [Fact]
    public async Task GetGameTrophiesAsync_UpstreamNotFound_ThrowsPsnApiException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.NotFound,
            """{"error":{"code":2105356,"message":"Resource not found"}}"""));

        var service = new PsnTrophyService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnApiException>(
            () => service.GetGameTrophiesAsync("token-123", "NPWR99999_00"));

        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
    }

    [Fact]
    public async Task GetGameTrophiesAsync_UpstreamUnauthorized_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.Unauthorized,
            """{"error":{"code":2105356,"message":"Expired token"}}"""));

        var service = new PsnTrophyService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.GetGameTrophiesAsync("expired-token", "NPWR20188_00"));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }

    [Fact]
    public async Task GetTitleTrophyGroupsAsync_ValidResponse_ReturnsBaseGameAndDlcGroups()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophySetVersion": "01.04",
              "trophyTitleName": "Astro's Playroom",
              "trophyTitleDetail": "All trophies for Astro's Playroom",
              "trophyTitleIconUrl": "https://img/title.png",
              "trophyTitlePlatform": "PS5",
              "definedTrophies": { "bronze": 35, "silver": 8, "gold": 2, "platinum": 1 },
              "trophyGroups": [
                {
                  "trophyGroupId": "default",
                  "trophyGroupName": "Astro's Playroom",
                  "trophyGroupDetail": "Base Game Trophies",
                  "trophyGroupIconUrl": "https://img/base.png",
                  "definedTrophies": { "bronze": 30, "silver": 6, "gold": 1, "platinum": 1 }
                },
                {
                  "trophyGroupId": "001",
                  "trophyGroupName": "Astro's Playroom [Add-on]",
                  "trophyGroupDetail": "Speedrun DLC",
                  "trophyGroupIconUrl": "https://img/dlc1.png",
                  "definedTrophies": { "bronze": 5, "silver": 2, "gold": 1, "platinum": 0 }
                }
              ]
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var result = await service.GetTitleTrophyGroupsAsync("token-123", "NPWR20188_00", npServiceName: "trophy2");

        Assert.Equal("01.04", result.TrophySetVersion);
        Assert.Equal("Astro's Playroom", result.TrophyTitleName);
        Assert.Equal("PS5", result.TrophyTitlePlatform);
        Assert.Equal(46, result.DefinedTrophies.Total);
        Assert.Equal(2, result.TrophyGroups.Count);

        Assert.Equal("default", result.TrophyGroups[0].TrophyGroupId);
        Assert.True(result.TrophyGroups[0].IsBaseGame);
        Assert.Equal(1, result.TrophyGroups[0].DefinedTrophies.Platinum);
        Assert.Null(result.TrophyGroups[0].Progress);
        Assert.Null(result.TrophyGroups[0].EarnedTrophies);

        Assert.Equal("001", result.TrophyGroups[1].TrophyGroupId);
        Assert.False(result.TrophyGroups[1].IsBaseGame);
        Assert.Equal(0, result.TrophyGroups[1].DefinedTrophies.Platinum);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Contains("/npCommunicationIds/NPWR20188_00/trophyGroups", req.RequestUri!.AbsolutePath);
        Assert.Contains("npServiceName=trophy2", req.RequestUri!.Query);
    }

    [Fact]
    public async Task GetTitleTrophyGroupsAsync_NullServiceName_OmitsQueryParameter()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """{"trophyGroups":[]}"""));

        var service = new PsnTrophyService(new HttpClient(handler));

        await service.GetTitleTrophyGroupsAsync("token-123", "NPWR20188_00", npServiceName: null);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Contains("/npCommunicationIds/NPWR20188_00/trophyGroups", req.RequestUri!.AbsolutePath);
        Assert.DoesNotContain("npServiceName", req.RequestUri!.Query);
    }

    [Theory]
    [InlineData(" ", "NPWR20188_00")]
    [InlineData("token-123", " ")]
    public async Task GetTitleTrophyGroupsAsync_BlankArguments_ThrowsArgumentExceptionWithoutHttpCalls(
        string accessToken,
        string npCommunicationId)
    {
        var handler = new MockHttpMessageHandler();
        var service = new PsnTrophyService(new HttpClient(handler));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetTitleTrophyGroupsAsync(accessToken, npCommunicationId));

        Assert.Empty(handler.RecordedRequests);
    }

    [Fact]
    public async Task GetGameTrophyGroupsAsync_MergesDefinitionsAndUserProgressPerGroup()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophySetVersion": "01.04",
              "trophyTitleName": "Bloodborne",
              "trophyTitlePlatform": "PS4",
              "definedTrophies": { "bronze": 24, "silver": 9, "gold": 6, "platinum": 1 },
              "trophyGroups": [
                {
                  "trophyGroupId": "default",
                  "trophyGroupName": "Bloodborne",
                  "definedTrophies": { "bronze": 20, "silver": 7, "gold": 6, "platinum": 1 }
                },
                {
                  "trophyGroupId": "001",
                  "trophyGroupName": "The Old Hunters",
                  "definedTrophies": { "bronze": 4, "silver": 2, "gold": 0, "platinum": 0 }
                }
              ]
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "trophySetVersion": "01.04",
              "hiddenFlag": false,
              "progress": 85,
              "earnedTrophies": { "bronze": 20, "silver": 7, "gold": 6, "platinum": 1 },
              "lastUpdatedDateTime": "2026-10-01T15:00:00Z",
              "trophyGroups": [
                {
                  "trophyGroupId": "default",
                  "progress": 100,
                  "earnedTrophies": { "bronze": 20, "silver": 7, "gold": 6, "platinum": 1 },
                  "lastUpdatedDateTime": "2026-10-01T15:00:00Z"
                }
              ]
            }
            """));

        var service = new PsnTrophyService(new HttpClient(handler));

        var result = await service.GetGameTrophyGroupsAsync(
            "token-123",
            "NPWR08312_00",
            npServiceName: "trophy",
            accountId: "9876543210");

        Assert.Equal("Bloodborne", result.TrophyTitleName);
        Assert.False(result.HiddenFlag);
        Assert.Equal(85, result.Progress);
        Assert.Equal(1, result.EarnedTrophies!.Platinum);
        Assert.Equal(2, result.TrophyGroups.Count);

        // Base game: 100% and platinum earned
        Assert.True(result.TrophyGroups[0].IsBaseGame);
        Assert.Equal(100, result.TrophyGroups[0].Progress);
        Assert.Equal(1, result.TrophyGroups[0].EarnedTrophies!.Platinum);
        Assert.Equal(DateTimeOffset.Parse("2026-10-01T15:00:00Z"), result.TrophyGroups[0].LastUpdatedDateTime);

        // DLC group not present in user progress payload handled safely
        Assert.False(result.TrophyGroups[1].IsBaseGame);
        Assert.Equal("The Old Hunters", result.TrophyGroups[1].TrophyGroupName);
        Assert.Null(result.TrophyGroups[1].Progress);
        Assert.Null(result.TrophyGroups[1].EarnedTrophies);

        Assert.Equal(2, handler.RecordedRequests.Count);
        Assert.Contains("/npCommunicationIds/NPWR08312_00/trophyGroups", handler.RecordedRequests[0].RequestUri!.AbsolutePath);
        Assert.Contains("npServiceName=trophy", handler.RecordedRequests[0].RequestUri!.Query);
        Assert.Contains("/users/9876543210/npCommunicationIds/NPWR08312_00/trophyGroups", handler.RecordedRequests[1].RequestUri!.AbsolutePath);
        Assert.Contains("npServiceName=trophy", handler.RecordedRequests[1].RequestUri!.Query);
    }

    [Theory]
    [InlineData(" ", "NPWR20188_00", "me")]
    [InlineData("token-123", " ", "me")]
    [InlineData("token-123", "NPWR20188_00", " ")]
    public async Task GetGameTrophyGroupsAsync_BlankArguments_ThrowsArgumentExceptionWithoutHttpCalls(
        string accessToken,
        string npCommunicationId,
        string accountId)
    {
        var handler = new MockHttpMessageHandler();
        var service = new PsnTrophyService(new HttpClient(handler));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetGameTrophyGroupsAsync(accessToken, npCommunicationId, accountId: accountId));

        Assert.Empty(handler.RecordedRequests);
    }

    [Fact]
    public async Task GetGameTrophyGroupsAsync_UpstreamUnauthorized_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.Unauthorized,
            """{"error":{"code":2105356,"message":"Expired token"}}"""));

        var service = new PsnTrophyService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.GetGameTrophyGroupsAsync("expired-token", "NPWR20188_00"));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }
}
