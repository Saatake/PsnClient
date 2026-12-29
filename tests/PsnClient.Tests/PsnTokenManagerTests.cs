using PsnClient.Abstractions;
using PsnClient.Exceptions;
using PsnClient.Models.Auth;
using PsnClient.Services;

namespace PsnClient.Tests;

public sealed class PsnTokenManagerTests
{
    private sealed class FakeAuthService : IPsnAuthService
    {
        public int RefreshCallCount => _refreshCallCount;
        private int _refreshCallCount;

        public Func<string, CancellationToken, Task<PsnAuthTokens>>? OnAuthenticate { get; set; }
        public Func<string, CancellationToken, Task<PsnAuthTokens>>? OnRefresh { get; set; }

        public Task<string> ExchangeNpssoForAccessCodeAsync(string npsso, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<PsnAuthTokens> ExchangeAccessCodeForTokensAsync(string accessCode, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<PsnAuthTokens> AuthenticateWithNpssoAsync(string npsso, CancellationToken cancellationToken = default) =>
            OnAuthenticate is not null
                ? OnAuthenticate(npsso, cancellationToken)
                : Task.FromResult(CreateValidTokens("initial-access", "initial-refresh"));

        public async Task<PsnAuthTokens> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref _refreshCallCount);
            if (OnRefresh is not null)
            {
                return await OnRefresh(refreshToken, cancellationToken);
            }

            return CreateValidTokens("refreshed-access", "refreshed-refresh");
        }
    }

    private static PsnAuthTokens CreateValidTokens(string access, string refresh, int expiresIn = 3600, int refreshExpiresIn = 5184000) =>
        new()
        {
            AccessToken = access,
            TokenType = "bearer",
            ExpiresIn = expiresIn,
            RefreshToken = refresh,
            RefreshTokenExpiresIn = refreshExpiresIn,
            ObtainedAt = DateTimeOffset.UtcNow
        };

    [Fact]
    public async Task InitializeWithNpssoAsync_AuthenticatesAndPersistsTokens()
    {
        var auth = new FakeAuthService();
        var store = new InMemoryPsnTokenStore();
        var manager = new PsnTokenManager(auth, store);

        var tokens = await manager.InitializeWithNpssoAsync("valid-npsso");
        var stored = await store.GetTokensAsync();
        var accessToken = await manager.GetValidAccessTokenAsync();

        Assert.Equal("initial-access", tokens.AccessToken);
        Assert.NotNull(stored);
        Assert.Equal("initial-access", accessToken);
        Assert.Equal(0, auth.RefreshCallCount);
    }

    [Fact]
    public async Task InitializeWithRefreshTokenAsync_RefreshesAndPersistsTokens()
    {
        var auth = new FakeAuthService();
        var store = new InMemoryPsnTokenStore();
        var manager = new PsnTokenManager(auth, store);

        var tokens = await manager.InitializeWithRefreshTokenAsync("saved-refresh");
        var accessToken = await manager.GetValidAccessTokenAsync();

        Assert.Equal("refreshed-access", tokens.AccessToken);
        Assert.Equal("refreshed-access", accessToken);
        Assert.Equal(1, auth.RefreshCallCount);
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_WhenAccessTokenExpired_RefreshesAutomaticallyAndSaves()
    {
        var auth = new FakeAuthService();
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(new PsnAuthTokens
        {
            AccessToken = "old-access",
            RefreshToken = "valid-refresh",
            ExpiresIn = 3600,
            RefreshTokenExpiresIn = 5184000,
            ObtainedAt = DateTimeOffset.UtcNow.AddHours(-2)
        });

        var manager = new PsnTokenManager(auth, store);

        var token = await manager.GetValidAccessTokenAsync();
        var stored = await store.GetTokensAsync();

        Assert.Equal("refreshed-access", token);
        Assert.Equal(1, auth.RefreshCallCount);
        Assert.Equal("refreshed-refresh", stored!.RefreshToken);
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_ForceRefreshTrue_RefreshesEvenIfNotExpired()
    {
        var auth = new FakeAuthService();
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(CreateValidTokens("still-valid", "valid-refresh"));

        var manager = new PsnTokenManager(auth, store);

        var token = await manager.GetValidAccessTokenAsync(forceRefresh: true);

        Assert.Equal("refreshed-access", token);
        Assert.Equal(1, auth.RefreshCallCount);
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_ConcurrentCallersOnExpiredToken_RefreshesOnlyOnce()
    {
        var auth = new FakeAuthService
        {
            OnRefresh = async (_, ct) =>
            {
                await Task.Delay(50, ct);
                return CreateValidTokens("single-refreshed-access", "single-refreshed-refresh");
            }
        };
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(new PsnAuthTokens
        {
            AccessToken = "expired-access",
            RefreshToken = "valid-refresh",
            ExpiresIn = 60,
            RefreshTokenExpiresIn = 5184000,
            ObtainedAt = DateTimeOffset.UtcNow.AddMinutes(-10)
        });

        var manager = new PsnTokenManager(auth, store);

        var tasks = Enumerable.Range(0, 10)
            .Select(_ => manager.GetValidAccessTokenAsync())
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Equal(1, auth.RefreshCallCount);
        Assert.All(results, token => Assert.Equal("single-refreshed-access", token));
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_RefreshResponseOmitsRefreshToken_PreservesExistingRefreshToken()
    {
        var auth = new FakeAuthService
        {
            OnRefresh = (_, _) => Task.FromResult(CreateValidTokens("new-access", string.Empty, expiresIn: 3600, refreshExpiresIn: 0))
        };
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(new PsnAuthTokens
        {
            AccessToken = "expired",
            RefreshToken = "original-refresh",
            ExpiresIn = 60,
            RefreshTokenExpiresIn = 5184000,
            ObtainedAt = DateTimeOffset.UtcNow.AddMinutes(-5)
        });

        var manager = new PsnTokenManager(auth, store);

        var token = await manager.GetValidAccessTokenAsync();
        var stored = await store.GetTokensAsync();

        Assert.Equal("new-access", token);
        Assert.Equal("original-refresh", stored!.RefreshToken);
        Assert.Equal(5184000, stored.RefreshTokenExpiresIn);
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_NoTokensStored_ThrowsPsnAuthenticationException()
    {
        var manager = new PsnTokenManager(new FakeAuthService(), new InMemoryPsnTokenStore());

        await Assert.ThrowsAsync<PsnAuthenticationException>(() => manager.GetValidAccessTokenAsync());
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_MissingRefreshToken_ThrowsPsnAuthenticationException()
    {
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(new PsnAuthTokens
        {
            AccessToken = "expired",
            RefreshToken = "",
            ExpiresIn = 60,
            ObtainedAt = DateTimeOffset.UtcNow.AddMinutes(-5)
        });

        var manager = new PsnTokenManager(new FakeAuthService(), store);

        await Assert.ThrowsAsync<PsnAuthenticationException>(() => manager.GetValidAccessTokenAsync());
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_ExpiredRefreshToken_ThrowsPsnAuthenticationExceptionWithoutCallingAuth()
    {
        var auth = new FakeAuthService();
        var store = new InMemoryPsnTokenStore();
        await store.SaveTokensAsync(new PsnAuthTokens
        {
            AccessToken = "expired",
            RefreshToken = "expired-refresh",
            ExpiresIn = 60,
            RefreshTokenExpiresIn = 120,
            ObtainedAt = DateTimeOffset.UtcNow.AddMinutes(-10)
        });

        var manager = new PsnTokenManager(auth, store);

        await Assert.ThrowsAsync<PsnAuthenticationException>(() => manager.GetValidAccessTokenAsync());
        Assert.Equal(0, auth.RefreshCallCount);
    }

    [Fact]
    public async Task ClearAsync_RemovesStoredTokens()
    {
        var store = new InMemoryPsnTokenStore();
        var manager = new PsnTokenManager(new FakeAuthService(), store);

        await manager.InitializeWithNpssoAsync("valid-npsso");
        await manager.ClearAsync();

        Assert.Null(await store.GetTokensAsync());
        await Assert.ThrowsAsync<PsnAuthenticationException>(() => manager.GetValidAccessTokenAsync());
    }
}
