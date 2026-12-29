using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PsnClient.Abstractions;
using PsnClient.DependencyInjection;
using PsnClient.Models.Auth;

namespace PsnClient.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void AddPsnClient_RegistersAllServicesAndConfiguresOptions()
    {
        var services = new ServiceCollection();
        services.AddPsnClient(opts =>
        {
            opts.AcceptLanguage = "pt-BR";
            opts.Timeout = TimeSpan.FromSeconds(15);
        });

        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IPsnClient>();
        var auth = provider.GetRequiredService<IPsnAuthService>();
        var games = provider.GetRequiredService<IPsnGameService>();
        var trophies = provider.GetRequiredService<IPsnTrophyService>();
        var profile = provider.GetRequiredService<IPsnProfileService>();
        var options = provider.GetRequiredService<IOptions<PsnClientOptions>>();

        Assert.NotNull(client);
        Assert.NotNull(client.Auth);
        Assert.NotNull(client.Games);
        Assert.NotNull(client.Trophies);
        Assert.NotNull(client.Profile);
        Assert.NotNull(auth);
        Assert.NotNull(games);
        Assert.NotNull(trophies);
        Assert.NotNull(profile);
        Assert.Equal("pt-BR", options.Value.AcceptLanguage);
        Assert.Equal(TimeSpan.FromSeconds(15), options.Value.Timeout);

        using var scope = provider.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IPsnTokenStore>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IPsnTokenManager>());
    }

    [Fact]
    public void AddPsnClient_WhenCustomScopedTokenStoreRegistered_UsesCustomStoreWithoutScopeViolation()
    {
        var services = new ServiceCollection();
        services.AddScoped<IPsnTokenStore, CustomScopedTokenStore>();
        services.AddPsnClient();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();

        var store = scope.ServiceProvider.GetRequiredService<IPsnTokenStore>();
        var manager = scope.ServiceProvider.GetRequiredService<IPsnTokenManager>();

        Assert.IsType<CustomScopedTokenStore>(store);
        Assert.NotNull(manager);
    }

    private sealed class CustomScopedTokenStore : IPsnTokenStore
    {
        public Task<PsnAuthTokens?> GetTokensAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<PsnAuthTokens?>(null);

        public Task SaveTokensAsync(PsnAuthTokens tokens, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task ClearTokensAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
