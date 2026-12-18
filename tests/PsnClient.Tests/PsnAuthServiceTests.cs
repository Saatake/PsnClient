using System.Net;
using PsnClient.Exceptions;
using PsnClient.Services;
using PsnClient.Tests.Helpers;

namespace PsnClient.Tests;

public sealed class PsnAuthServiceTests
{
    [Fact]
    public async Task ExchangeNpssoForAccessCodeAsync_ValidRedirect_ReturnsCodeAndSendsCookie()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.RedirectResponse(
            HttpStatusCode.Found,
            "com.scee.psxandroid.scecompcall://redirect?code=v3.abc123&cid=xyz"));

        var service = new PsnAuthService(new HttpClient(handler));

        var code = await service.ExchangeNpssoForAccessCodeAsync("my-64-char-npsso-token");

        Assert.Equal("v3.abc123", code);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Equal(HttpMethod.Get, req.Method);
        Assert.Contains("ca.account.sony.com/api/authz/v3/oauth/authorize", req.RequestUri!.ToString());
        Assert.Contains("client_id=09515159-7237-4370-9b40-3806e67c0891", req.RequestUri.Query);
        Assert.True(req.Headers.TryGetValue("Cookie", out var cookies));
        Assert.Contains("npsso=my-64-char-npsso-token", cookies);
    }

    [Fact]
    public async Task ExchangeNpssoForAccessCodeAsync_RedirectWithError_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.RedirectResponse(
            HttpStatusCode.Found,
            "com.scee.psxandroid.scecompcall://redirect?error=login_required&error_description=User+authentication+required"));

        var service = new PsnAuthService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.ExchangeNpssoForAccessCodeAsync("expired-npsso"));

        Assert.Equal("login_required", ex.ErrorCode);
    }

    [Fact]
    public async Task ExchangeNpssoForAccessCodeAsync_MissingLocationHeader_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.Found));

        var service = new PsnAuthService(new HttpClient(handler));

        await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.ExchangeNpssoForAccessCodeAsync("some-npsso"));
    }

    [Fact]
    public async Task ExchangeAccessCodeForTokensAsync_ValidCode_SendsBasicAuthAndParsesTokens()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "access_token": "eyJ-access",
              "token_type": "bearer",
              "expires_in": 3599,
              "scope": "psn:mobile.v2.core psn:clientapp",
              "id_token": "eyJ-id",
              "refresh_token": "refresh-xyz",
              "refresh_token_expires_in": 5183999
            }
            """));

        var service = new PsnAuthService(new HttpClient(handler));

        var tokens = await service.ExchangeAccessCodeForTokensAsync("v3.code123");

        Assert.Equal("eyJ-access", tokens.AccessToken);
        Assert.Equal("refresh-xyz", tokens.RefreshToken);
        Assert.Equal(3599, tokens.ExpiresIn);
        Assert.False(tokens.IsExpired);
        Assert.True(tokens.ExpiresAt > tokens.ObtainedAt);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.True(req.Headers.TryGetValue("Authorization", out var authHeaders));
        Assert.Contains("Basic MDk1MTUxNTktNzIzNy00MzcwLTliNDAtMzgwNmU2N2MwODkxOnVjUGprYTV0bnRCMktxc1A=", authHeaders);
        Assert.Contains("grant_type=authorization_code", req.Body);
        Assert.Contains("code=v3.code123", req.Body);
        Assert.Contains("token_format=jwt", req.Body);
    }

    [Fact]
    public async Task RefreshAccessTokenAsync_ValidRefreshToken_SendsRefreshGrantAndParsesTokens()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "access_token": "eyJ-new-access",
              "token_type": "bearer",
              "expires_in": 3599,
              "scope": "psn:mobile.v2.core psn:clientapp",
              "refresh_token": "refresh-new",
              "refresh_token_expires_in": 5183999
            }
            """));

        var service = new PsnAuthService(new HttpClient(handler));

        var tokens = await service.RefreshAccessTokenAsync("old-refresh");

        Assert.Equal("eyJ-new-access", tokens.AccessToken);
        Assert.Equal("refresh-new", tokens.RefreshToken);

        var req = Assert.Single(handler.RecordedRequests);
        Assert.Contains("grant_type=refresh_token", req.Body);
        Assert.Contains("refresh_token=old-refresh", req.Body);
        Assert.Contains("token_format=jwt", req.Body);
    }

    [Fact]
    public async Task AuthenticateWithNpssoAsync_ValidFlow_ExecutesAuthorizeThenToken()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.RedirectResponse(
            HttpStatusCode.Found,
            "com.scee.psxandroid.scecompcall://redirect?code=v3.step1code"));
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.OK,
            """
            {
              "access_token": "final-access-token",
              "token_type": "bearer",
              "expires_in": 3600,
              "scope": "psn:mobile.v2.core psn:clientapp",
              "refresh_token": "final-refresh-token",
              "refresh_token_expires_in": 5184000
            }
            """));

        var service = new PsnAuthService(new HttpClient(handler));

        var tokens = await service.AuthenticateWithNpssoAsync("valid-npsso");

        Assert.Equal("final-access-token", tokens.AccessToken);
        Assert.Equal(2, handler.RecordedRequests.Count);
        Assert.Contains("code=v3.step1code", handler.RecordedRequests[1].Body);
    }

    [Fact]
    public async Task ExchangeAccessCodeForTokensAsync_BadRequestFromSony_ThrowsPsnAuthenticationException()
    {
        var handler = new MockHttpMessageHandler();
        handler.Enqueue(MockHttpMessageHandler.JsonResponse(
            HttpStatusCode.BadRequest,
            """{"error":"invalid_grant","error_description":"Invalid authorization code"}"""));

        var service = new PsnAuthService(new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<PsnAuthenticationException>(
            () => service.ExchangeAccessCodeForTokensAsync("bad-code"));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("invalid_grant", ex.ErrorCode);
    }
}
