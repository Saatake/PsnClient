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

    [Fact]
    public async Task GetAccountIdByOnlineIdAsync_MultipleSearchResults_MatchesExactOnlineIdCaseInsensitively()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "domainResponses": [
                {
                  "domain": "SocialAllAccounts",
                  "results": [
                    { "socialMetadata": { "accountId": "111111", "onlineId": "PlayerOne123" } },
                    { "socialMetadata": { "accountId": "222222", "onlineId": "playerone" } },
                    { "socialMetadata": { "accountId": "333333", "onlineId": "PlayerOneBR" } }
                  ]
                }
              ]
            }
            """));

        var httpClient = new HttpClient(handler);
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        var accountId = await profileService.GetAccountIdByOnlineIdAsync("token-123", "PlayerOne");

        Assert.Equal("222222", accountId);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Contains("/api/search/v1/universalSearch", req.RequestUri!.AbsolutePath);
        Assert.Contains("\"searchTerm\":\"PlayerOne\"", req.Body);
        Assert.Contains("SocialAllAccounts", req.Body);
    }

    [Fact]
    public async Task GetAccountIdByOnlineIdAsync_OnlyPartialMatchesOrEmpty_ReturnsNull()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "domainResponses": [
                {
                  "domain": "SocialAllAccounts",
                  "results": [
                    { "socialMetadata": { "accountId": "111111", "onlineId": "PlayerOne_Other" } }
                  ]
                }
              ]
            }
            """));

        var httpClient = new HttpClient(handler);
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        var accountId = await profileService.GetAccountIdByOnlineIdAsync("token-123", "PlayerOne");

        Assert.Null(accountId);
    }

    [Fact]
    public async Task GetProfileByOnlineIdAsync_ExistingUser_ResolvesAccountIdAndFetchesProfile()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "domainResponses": [
                {
                  "domain": "SocialAllAccounts",
                  "results": [
                    { "socialMetadata": { "accountId": "777888999", "onlineId": "PlayerOne" } }
                  ]
                }
              ]
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "onlineId": "PlayerOne",
              "isPlus": true,
              "avatars": []
            }
            """));

        var httpClient = new HttpClient(handler);
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        var profile = await profileService.GetProfileByOnlineIdAsync("token-123", "PlayerOne");

        Assert.Equal("777888999", profile.AccountId);
        Assert.Equal("PlayerOne", profile.OnlineId);
        Assert.Equal(2, handler.RecordedRequests.Count);
        Assert.Contains("/users/777888999/profiles", handler.RecordedRequests[1].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetProfileByOnlineIdAsync_UserNotFound_ThrowsPsnApiExceptionNotFound()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """{ "domainResponses": [] }"""));

        var httpClient = new HttpClient(handler);
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        var ex = await Assert.ThrowsAsync<PsnApiException>(
            () => profileService.GetProfileByOnlineIdAsync("token-123", "NonExistentUser999"));

        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
    }

    [Theory]
    [InlineData(" ", "PlayerOne")]
    [InlineData("token-123", " ")]
    public async Task GetAccountIdByOnlineIdAsync_BlankArguments_ThrowsArgumentException(string token, string onlineId)
    {
        var httpClient = new HttpClient(new MockHttpMessageHandler());
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        await Assert.ThrowsAsync<ArgumentException>(
            () => profileService.GetAccountIdByOnlineIdAsync(token, onlineId));
    }

    [Fact]
    public async Task GetAccountIdByOnlineIdAsync_Unauthorized_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.Unauthorized,
            """{"error":{"code":2105356,"message":"Expired token"}}"""));

        var httpClient = new HttpClient(handler);
        var profileService = new PsnProfileService(httpClient, new PsnTrophyService(httpClient));

        await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => profileService.GetAccountIdByOnlineIdAsync("expired-token", "PlayerOne"));
    }
}
