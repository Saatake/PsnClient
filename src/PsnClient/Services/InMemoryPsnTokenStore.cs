using PsnClient.Abstractions;
using PsnClient.Models.Auth;

namespace PsnClient.Services;

/// <summary>
/// Thread-safe in-memory implementation of <see cref="IPsnTokenStore"/> suitable for single-process apps, workers, and tests.
/// </summary>
public sealed class InMemoryPsnTokenStore : IPsnTokenStore
{
    private readonly object _syncRoot = new();
    private PsnAuthTokens? _tokens;

    /// <inheritdoc />
    public Task<PsnAuthTokens?> GetTokensAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_syncRoot)
        {
            return Task.FromResult(_tokens);
        }
    }

    /// <inheritdoc />
    public Task SaveTokensAsync(PsnAuthTokens tokens, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncRoot)
        {
            _tokens = tokens;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task ClearTokensAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_syncRoot)
        {
            _tokens = null;
        }

        return Task.CompletedTask;
    }
}
