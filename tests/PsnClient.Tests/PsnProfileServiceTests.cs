using System.Net;
using PsnClient.Exceptions;
using PsnClient.Services;
using PsnClient.Tests.Helpers;

namespace PsnClient.Tests;

public sealed class PsnProfileServiceTests
{
    [Fact]
    public async Task GetProfileAsync_NumericAccountId_CallsProfileDirectly()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "onlineId": "RafaelPSN",
              "aboutMe": "Playing Souls games",
              "languages": ["pt-BR", "en-US"],
              "isPlus": true,
              "isOfficiallyVerified": false,
              "avatars": [
                { "size": "xl", "url": "https://static-resource.np.community.playstation.net/avatar.png" }
              ]
            }
            """));

        var httpClient = new HttpClient(handler);
        var trophyService = new PsnTrophyService(httpClient);
        var profileService = new PsnProfileService(httpClient, trophyService);

        var profile = await profileService.GetProfileAsync("token-123", "9876543210");

        Assert.Equal("9876543210", profile.AccountId);
        Assert.Equal("RafaelPSN", profile.OnlineId);
        Assert.True(profile.IsPlus);
        Assert.Single(profile.Avatars);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Contains("/users/9876543210/profiles", req.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetProfileAsync_MeAccountId_ResolvesNumericIdViaTrophySummaryFirst()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "accountId": "555666777888",
              "trophyLevel": 120,
              "earnedTrophies": { "bronze": 10, "silver": 5, "gold": 2, "platinum": 1 }
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "onlineId": "RafaelMe",
              "isPlus": false,
              "avatars": []
            }
            """));

        var httpClient = new HttpClient(handler);
        var trophyService = new PsnTrophyService(httpClient);
        var profileService = new PsnProfileService(httpClient, trophyService);

        var profile = await profileService.GetProfileAsync("token-123", "me");

        Assert.Equal("555666777888", profile.AccountId);
        Assert.Equal("RafaelMe", profile.OnlineId);
        Assert.Equal(2, handler.RecordedRequests.Count);
        Assert.Contains("/users/me/trophySummary", handler.RecordedRequests[0].RequestUri!.AbsolutePath);
        Assert.Contains("/users/555666777888/profiles", handler.RecordedRequests[1].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetProfileAsync_ForbiddenOrNotFound_ThrowsPsnApiException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.Forbidden,
            """{"error":{"code":2107648,"message":"Not permitted"}}"""));

        var httpClient = new HttpClient(handler);
        var trophyService = new PsnTrophyService(httpClient);
        var profileService = new PsnProfileService(httpClient, trophyService);

        var ex = await Assert.ThrowsAsync<PsnApiException>(
            () => profileService.GetProfileAsync("token-123", "9876543210"));

        Assert.Equal(HttpStatusCode.Forbidden, ex.StatusCode);
        Assert.Equal("2107648", ex.ErrorCode);
    }
}
