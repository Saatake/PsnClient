using System.Net;
using Microsoft.Extensions.Options;
using PsnClient.Exceptions;
using PsnClient.Models.Auth;
using PsnClient.Models.Games;
using PsnClient.Services;
using PsnClient.Tests.Helpers;

namespace PsnClient.Tests;

public sealed class PsnGameServiceTests
{
    [Fact]
    public async Task GetPlayedGamesAsync_ValidResponse_ParsesPlayDurationAndSendsHeaders()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "titles": [
                {
                  "titleId": "PPSA01234_00",
                  "name": "Elden Ring",
                  "localizedName": "ELDEN RING",
                  "imageUrl": "https://image.api.playstation.com/default.png",
                  "localizedImageUrl": "https://image.api.playstation.com/ptbr.png",
                  "category": "ps5_native_game",
                  "playCount": 42,
                  "firstPlayedDateTime": "2024-01-15T14:30:00Z",
                  "lastPlayedDateTime": "2026-03-28T20:15:45Z",
                  "playDuration": "PT145H30M12S"
                }
              ],
              "totalItemCount": 1
            }
            """));

        var options = Options.Create(new PsnClientOptions { AcceptLanguage = "pt-BR" });
        var service = new PsnGameService(new HttpClient(handler), options);

        var response = await service.GetPlayedGamesAsync(
            "token-123",
            categories: [PsnGameCategories.Ps4Game, PsnGameCategories.Ps5NativeGame]);

        var game = Assert.Single(response.Titles);
        Assert.Equal("PPSA01234_00", game.TitleId);
        Assert.Equal("ELDEN RING", game.DisplayName);
        Assert.Equal("https://image.api.playstation.com/ptbr.png", game.CoverImageUrl);
        Assert.Equal(42, game.PlayCount);
        Assert.Equal(new TimeSpan(145, 30, 12), game.PlayDuration);
        Assert.Equal(145.5, game.TotalHoursPlayed);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Contains("categories=ps4_game,ps5_native_game", req.RequestUri!.Query);
        Assert.True(req.Headers.TryGetValue("Authorization", out var authHeaders));
        Assert.Contains("Bearer token-123", authHeaders);
        Assert.True(req.Headers.TryGetValue("Accept-Language", out var langHeaders));
        Assert.Contains("pt-BR", langHeaders);
    }

    [Fact]
    public async Task GetAllPlayedGamesAsync_MultiplePages_FollowsNextOffsetUntilNull()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "titles": [
                { "titleId": "G1", "name": "Game 1", "playDuration": "PT10H" }
              ],
              "nextOffset": 1,
              "totalItemCount": 2
            }
            """));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "titles": [
                { "titleId": "G2", "name": "Game 2", "playDuration": "PT20H" }
              ],
              "nextOffset": null,
              "totalItemCount": 2
            }
            """));

        var service = new PsnGameService(new HttpClient(handler));

        var games = await service.GetAllPlayedGamesAsync("token-123", pageSize: 1);

        Assert.Equal(2, games.Count);
        Assert.Equal("G1", games[0].TitleId);
        Assert.Equal("G2", games[1].TitleId);
        Assert.Equal(2, handler.RecordedRequests.Count);
        Assert.Contains("offset=0", handler.RecordedRequests[0].RequestUri!.Query);
        Assert.Contains("offset=1", handler.RecordedRequests[1].RequestUri!.Query);
    }

    [Fact]
    public async Task GetPlayedGamesAsync_Unauthorized_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.Unauthorized,
            """{"error":{"code":2105356,"message":"Expired token"}}"""));

        var service = new PsnGameService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.GetPlayedGamesAsync("expired-token"));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
        Assert.Equal("2105356", ex.ErrorCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(301)]
    public async Task GetPlayedGamesAsync_InvalidLimit_ThrowsArgumentOutOfRangeException(int invalidLimit)
    {
        var service = new PsnGameService(new HttpClient(new MockHttpMessageHandler()));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetPlayedGamesAsync("token", limit: invalidLimit));
    }

    [Fact]
    public async Task GetAllPlayedGamesAsync_NonAdvancingNextOffset_StopsSafely()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "titles": [
                { "titleId": "G1", "name": "Game 1", "playDuration": "PT1H" }
              ],
              "nextOffset": 0,
              "totalItemCount": 1
            }
            """));

        var service = new PsnGameService(new HttpClient(handler));

        var games = await service.GetAllPlayedGamesAsync("token-123");

        Assert.Single(games);
        Assert.Single(handler.RecordedRequests);
    }
}
