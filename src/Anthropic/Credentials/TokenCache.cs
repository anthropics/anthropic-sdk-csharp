using System;
using System.Threading;
using System.Threading.Tasks;

namespace Anthropic.Credentials;

/// <summary>
/// Thread-safe two-tier proactive token cache.
///
/// <para>Advisory refresh (120s before expiry): triggers a background refresh and serves the
/// stale token. If the refresh fails, the stale token is returned.</para>
///
/// <para>Mandatory refresh (30s before expiry): blocks until a fresh token is obtained.
/// If the refresh fails, the exception is raised to the caller.</para>
/// </summary>
internal sealed class TokenCache : IAccessTokenProvider
{
    private readonly IAccessTokenProvider _inner;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private volatile AccessToken? _cached;
    private Task? _backgroundRefresh;
    private long _lastAdvisoryFailureUnix;
    private volatile bool _disposed;

    internal TokenCache(IAccessTokenProvider inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public async ValueTask<AccessToken> GetTokenAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default
    )
    {
        if (forceRefresh)
        {
            return await ReplaceAsync(rejectedToken: null, cancellationToken).ConfigureAwait(false);
        }

        var token = _cached;

        if (token == null)
        {
            return await RefreshAndCacheAsync(forceRefresh: false, cancellationToken)
                .ConfigureAwait(false);
        }

        if (token.ExpiresAt == null)
        {
            return token;
        }

        var remaining = token.ExpiresAt.Value - DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        if (remaining > CredentialsConstants.AdvisoryRefreshSeconds)
        {
            return token;
        }

        if (remaining > CredentialsConstants.MandatoryRefreshSeconds)
        {
            // Advisory: background refresh, serve stale.
            // Skip when the previous advisory attempt just failed — avoids hammering
            // the token endpoint while still inside the grace window.
            var lastFailure = Interlocked.Read(ref _lastAdvisoryFailureUnix);
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (
                lastFailure == 0
                || now - lastFailure >= CredentialsConstants.AdvisoryRefreshBackoffSeconds
            )
            {
                TryStartBackgroundRefresh();
            }
            return token;
        }

        // Mandatory: block on refresh
        return await RefreshAndCacheAsync(forceRefresh: false, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Drops the cached token, unless it has already replaced <paramref name="rejectedToken"/>.
    /// </summary>
    internal void Invalidate(string? rejectedToken)
    {
        var current = _cached;
        if (rejectedToken == null || current?.Token == rejectedToken)
        {
            Interlocked.CompareExchange(ref _cached, null, current);
        }
    }

    /// <summary>
    /// Forces a refresh, unless a usable token has already replaced
    /// <paramref name="rejectedToken"/>.
    /// </summary>
    internal Task<AccessToken> ReplaceAsync(
        string? rejectedToken,
        CancellationToken cancellationToken
    )
    {
        Invalidate(rejectedToken);
        return RefreshAndCacheAsync(forceRefresh: true, cancellationToken, rejectedToken);
    }

    private async Task<AccessToken> RefreshAndCacheAsync(
        bool forceRefresh,
        CancellationToken cancellationToken,
        string? rejectedToken = null
    )
    {
        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Double-check: another thread may have refreshed while we waited.
            // A forced refresh also uses that token, if it isn't the rejected one.
            if (!forceRefresh || rejectedToken != null)
            {
                var current = _cached;
                if (current != null && current.Token != rejectedToken)
                {
                    if (current.ExpiresAt == null)
                    {
                        return current;
                    }

                    var remaining =
                        current.ExpiresAt.Value - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    // A background refresh can swap in a different token that is rejected too.
                    // A file's token changes only when some process has refreshed it.
                    var minimum =
                        forceRefresh && _inner is not CredentialsFileProvider
                            ? CredentialsConstants.AdvisoryRefreshSeconds
                            : CredentialsConstants.MandatoryRefreshSeconds;
                    if (remaining > minimum)
                    {
                        return current;
                    }
                }
            }

            var newToken = await _inner
                .GetTokenAsync(forceRefresh, cancellationToken)
                .ConfigureAwait(false);
            _cached = newToken;
            return newToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private void TryStartBackgroundRefresh()
    {
        if (!_refreshLock.Wait(0))
        {
            // Another refresh is already in progress
            return;
        }

        try
        {
            if (_backgroundRefresh != null && !_backgroundRefresh.IsCompleted)
            {
                // Already have a background refresh running
                _refreshLock.Release();
                return;
            }

            _backgroundRefresh = Task.Run(async () =>
            {
                try
                {
                    var newToken = await _inner
                        .GetTokenAsync(forceRefresh: false, CancellationToken.None)
                        .ConfigureAwait(false);
                    _cached = newToken;
                    Interlocked.Exchange(ref _lastAdvisoryFailureUnix, 0);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Advisory refresh failure: swallow, serve stale, back off briefly.
                    Console.Error.WriteLine(
                        "anthropic: background token refresh failed "
                            + $"({ex.GetType().Name}); serving cached token"
                    );
                    Interlocked.Exchange(
                        ref _lastAdvisoryFailureUnix,
                        DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    );
                }
                finally
                {
                    if (!_disposed)
                    {
                        try
                        {
                            _refreshLock.Release();
                        }
                        catch (ObjectDisposedException) { }
                    }
                }
            });
        }
        catch
        {
            _refreshLock.Release();
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _refreshLock.Dispose();
        _inner.Dispose();
    }
}
