using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class TcpKeepAliveTest
{
#if NET
    [Fact]
    public async Task DefaultHandler_EnablesKeepAlive()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var handler = (SocketsHttpHandler)ClientOptions.CreateHttpClientHandler();
        handler.UseProxy = false;
        var connected = new TaskCompletionSource<Socket>();
        handler.PlaintextStreamFilter = (context, _) =>
        {
            connected.SetResult(((NetworkStream)context.PlaintextStream).Socket);
            return new(context.PlaintextStream);
        };
        using var httpClient = new HttpClient(handler);

        // The listener never responds, so the request finishes first only if it fails.
        var response = httpClient.GetAsync(
            "http://" + listener.LocalEndpoint,
            TestContext.Current.CancellationToken
        );
        await await Task.WhenAny(connected.Task, response);

        var socket = await connected.Task;
        const SocketOptionLevel tcp = SocketOptionLevel.Tcp;
        Assert.NotEqual(
            0,
            socket.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive)
        );
        Assert.Equal(60, socket.GetSocketOption(tcp, SocketOptionName.TcpKeepAliveTime));
        Assert.Equal(60, socket.GetSocketOption(tcp, SocketOptionName.TcpKeepAliveInterval));
        Assert.Equal(5, socket.GetSocketOption(tcp, SocketOptionName.TcpKeepAliveRetryCount));
    }
#else
    [Fact]
    public async Task DefaultHandler_EnablesKeepAlive()
    {
        var uri = new Uri("http://127.0.0.1:2");
        using var httpClient = new HttpClient(ClientOptions.CreateHttpClientHandler());

        // The handler enables it before it connects, so it doesn't matter if the request fails.
        await Record.ExceptionAsync(() =>
            httpClient.GetAsync(uri, TestContext.Current.CancellationToken)
        );

        // .NET Framework has no public way to read these settings or to reach the socket.
        object Field(string name) =>
            typeof(ServicePoint)
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(ServicePointManager.FindServicePoint(uri));
        Assert.True((bool)Field("m_UseTcpKeepAlive"));
        Assert.Equal(60_000, Field("m_TcpKeepAliveTime"));
        Assert.Equal(60_000, Field("m_TcpKeepAliveInterval"));
    }
#endif
}
