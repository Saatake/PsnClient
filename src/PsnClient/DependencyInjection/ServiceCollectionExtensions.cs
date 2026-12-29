using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using PsnClient.Abstractions;
using PsnClient.Models.Auth;
using PsnClient.Services;

namespace PsnClient.DependencyInjection;

/// <summary>
/// Extension methods for registering <see cref="IPsnClient"/> and its underlying PSN services in a dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers PlayStation Network client services (<see cref="IPsnClient"/>, <see cref="IPsnAuthService"/>,
    /// <see cref="IPsnGameService"/>, <see cref="IPsnTrophyService"/>, and <see cref="IPsnProfileService"/>).
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configure">An optional action to customize <see cref="PsnClientOptions"/>.</param>
    /// <returns>The modified <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddPsnClient(
        this IServiceCollection services,
        Action<PsnClientOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var optionsBuilder = services.AddOptions<PsnClientOptions>();
        if (configure is not null)
        {
            optionsBuilder.Configure(configure);
        }

        services.AddHttpClient<IPsnAuthService, PsnAuthService>(ConfigureTimeout)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            });

        services.AddHttpClient<IPsnGameService, PsnGameService>(ConfigureTimeout);
        services.AddHttpClient<IPsnTrophyService, PsnTrophyService>(ConfigureTimeout);
        services.AddHttpClient<IPsnProfileService, PsnProfileService>(ConfigureTimeout);

        services.AddTransient<IPsnClient, Services.PsnClient>();
        services.TryAddSingleton<IPsnTokenStore, InMemoryPsnTokenStore>();
        services.TryAddScoped<IPsnTokenManager, PsnTokenManager>();

        return services;
    }

    private static void ConfigureTimeout(IServiceProvider sp, HttpClient client)
    {
        client.Timeout = sp.GetRequiredService<IOptions<PsnClientOptions>>().Value.Timeout;
    }
}
