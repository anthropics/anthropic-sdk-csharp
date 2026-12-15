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

    [Fact(Timeout = 10_000)]
    public async Task ConnectAsync_FallsBackWhenAnAddressHangs()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Needs a second loopback address");
        var hangingAddress = IPAddress.Parse("127.0.0.1");
        var workingAddress = IPAddress.Parse("127.0.0.2");

        // Linux drops connection attempts once the backlog is full.
        using var hanging = new TcpListener(hangingAddress, 0);
        hanging.Start(backlog: 0);
        var port = ((IPEndPoint)hanging.LocalEndpoint).Port;
        using var queued = new TcpClient();
        await queued.ConnectAsync(hangingAddress, port, TestContext.Current.CancellationToken);

        using var working = new TcpListener(workingAddress, port);
        working.Start();

        using var socket = await TcpKeepAlive.ConnectAsync(
            [hangingAddress, workingAddress],
            port,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(workingAddress, ((IPEndPoint)socket.RemoteEndPoint!).Address.MapToIPv4());
    }

    [Fact]
    public async Task ConnectAsync_ReachesIPv4MappedAddress()
    {
        Assert.SkipUnless(Socket.OSSupportsIPv6, "Needs IPv6 sockets");
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        using var socket = await TcpKeepAlive.ConnectAsync(
            [IPAddress.Parse("::ffff:127.0.0.1")],
            ((IPEndPoint)listener.LocalEndpoint).Port,
            TestContext.Current.CancellationToken
        );

        Assert.True(socket.Connected);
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
