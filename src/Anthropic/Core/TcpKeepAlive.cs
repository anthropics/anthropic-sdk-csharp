using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Anthropic.Core;

/// <summary>
/// Keeps a NAT or firewall from dropping a connection that is silent while it waits for a response.
/// </summary>
static class TcpKeepAlive
{
    const int IntervalSeconds = 60;

#if NET
    const int RetryCount = 5;
    const int HeadStartMs = 250;

    internal static async ValueTask<Stream> ConnectAsync(
        SocketsHttpConnectionContext context,
        CancellationToken cancellationToken
    )
    {
        var addresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, cancellationToken)
            .ConfigureAwait(false);
        var socket = await ConnectAsync(addresses, context.DnsEndPoint.Port, cancellationToken)
            .ConfigureAwait(false);
        try
        {
            // Create this first: it throws if a rejected option has marked the socket disconnected.
            var stream = new NetworkStream(socket, ownsSocket: true);
            Enable(socket);
            return stream;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Connects to whichever address answers first, so that one that hangs doesn't block the rest.
    /// </summary>
    internal static async Task<Socket> ConnectAsync(
        IPAddress[] addresses,
        int port,
        CancellationToken cancellationToken
    )
    {
        using var race = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        Socket? winner = null;

        async Task AttemptAsync(IPAddress address)
        {
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp)
            {
                NoDelay = true,
            };
            try
            {
                await socket.ConnectAsync(address, port, race.Token).ConfigureAwait(false);
                if (Interlocked.CompareExchange(ref winner, socket, null) == null)
                {
                    race.Cancel();
                }
            }
            finally
            {
                if (winner != socket)
                {
                    socket.Dispose();
                }
            }
        }

        // Alternates between IPv6 and IPv4, so that getting past a broken one takes a single delay.
        var alternating = addresses
            .GroupBy(address => address.AddressFamily)
            .SelectMany(family => family.Select((address, rank) => (address, rank)))
            .OrderBy(candidate => candidate.rank);
        var attempts = new List<Task>();
        foreach (var (address, _) in alternating)
        {
            attempts.Add(AttemptAsync(address));
            await Task.WhenAny(attempts[^1], Task.Delay(HeadStartMs, race.Token))
                .ConfigureAwait(false);
            if (race.IsCancellationRequested)
            {
                break;
            }
        }

        var all = Task.WhenAll(attempts);
        await all.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        if (winner == null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await all.ConfigureAwait(false);
        }
        return winner ?? throw new SocketException((int)SocketError.NoData);
    }

    static void Enable(Socket socket)
    {
        const SocketOptionLevel tcp = SocketOptionLevel.Tcp;
        try
        {
            socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
            socket.SetSocketOption(tcp, SocketOptionName.TcpKeepAliveTime, IntervalSeconds);
            socket.SetSocketOption(tcp, SocketOptionName.TcpKeepAliveInterval, IntervalSeconds);
            socket.SetSocketOption(tcp, SocketOptionName.TcpKeepAliveRetryCount, RetryCount);
        }
        // Windows Server 2016 and older don't have the retry count.
        catch (SocketException) { }
    }
#else
    internal static void Enable(Uri uri)
    {
        const int intervalMs = IntervalSeconds * 1000;
        try
        {
            var servicePoint = ServicePointManager.FindServicePoint(
                uri,
                WebRequest.DefaultWebProxy
            );
            servicePoint.SetTcpKeepAlive(true, intervalMs, intervalMs);
            // An HTTPS tunnel through a proxy uses the settings of the proxy's own address.
            ServicePointManager
                .FindServicePoint(servicePoint.Address)
                .SetTcpKeepAlive(true, intervalMs, intervalMs);
        }
        // Outside .NET Framework, this can throw in a browser or with a proxy that isn't http://.
        catch (NotSupportedException) { }
    }
#endif
}
