using System;
using System.IO;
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

    internal static async ValueTask<Stream> ConnectAsync(
        SocketsHttpConnectionContext context,
        CancellationToken cancellationToken
    )
    {
        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            // On Unix before .NET 10, this throws if the keep-alive options are already set.
            await socket.ConnectAsync(context.DnsEndPoint, cancellationToken).ConfigureAwait(false);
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
