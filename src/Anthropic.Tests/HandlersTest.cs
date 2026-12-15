using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;
using Moq;
using Moq.Protected;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests;

public class HandlersTest : TestBase
{
    record class BlankParams : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage _request,
            ClientOptions _options
        )
        {
            // do nothing
        }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/something");
        }
    }

    sealed class RecordingHandler : DelegatingHandler
    {
        private readonly List<string> _calls;
        private readonly string _name;

        public RecordingHandler(List<string> calls, string name)
        {
            _calls = calls;
            _name = name;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            _calls.Add(_name);
            return base.SendAsync(request, cancellationToken);
        }
    }

    [Fact]
    public async Task HandlersAttach_LastIsInnermost()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                new HttpResponseMessage()
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("foo"),
                }
            );

        var httpClient = new HttpClient(handlerMock.Object);
        var calls = new List<string>();
        var handlers = new List<DelegatingHandler>
        {
            new RecordingHandler(calls, "outer"),
            new RecordingHandler(calls, "inner"),
        };

        AnthropicClient client = new() { HttpClient = httpClient, Handlers = handlers };

        // Mutating the original list after construction has no effect on the client.
        handlers.Add(new RecordingHandler(calls, "late"));

        var resp = await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(["outer", "inner"], calls);

        handlerMock
            .Protected()
            .Verify(
                "SendAsync",
                Times.Exactly(1),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            );
    }

    [Fact]
    public async Task CreatedHandler_Works()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                new HttpResponseMessage()
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("foo"),
                }
            );

        var httpClient = new HttpClient(handlerMock.Object);
        var calls = new List<string>();
        var handler = Handler.Create(
            async (request, next, cancellationToken) =>
            {
                calls.Add("before");
                var response = await next(request, cancellationToken);
                calls.Add("after");
                return response;
            }
        );

        AnthropicClient client = new() { HttpClient = httpClient, Handlers = [handler] };

        var resp = await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal(["before", "after"], calls);
    }

    [Fact]
    public async Task WithOptions_SequentialRequests_DoesNotReattachHandlers()
    {
        const string messageJson = """
            {"id":"msg_x","type":"message","role":"assistant","model":"claude-sonnet-4-5","content":[{"type":"text","text":"hi"}],"stop_reason":"end_turn","stop_sequence":null,"usage":{"input_tokens":1,"output_tokens":1}}
            """;
        var calls = 0;

        AnthropicClient client = new()
        {
            ApiKey = "my-anthropic-api-key",
            Handlers =
            [
                Handler.Create(
                    (request, next, cancellationToken) =>
                    {
                        calls++;
                        return Task.FromResult(
                            new HttpResponseMessage(HttpStatusCode.OK)
                            {
                                Content = new StringContent(
                                    messageJson,
                                    Encoding.UTF8,
                                    "application/json"
                                ),
                            }
                        );
                    }
                ),
            ],
        };

        MessageCreateParams parameters = new()
        {
            MaxTokens = 64,
            Messages = [new BetaUserMessageParam { Content = "hello" }],
            Model = Messages::Model.ClaudeSonnet5_5,
        };

        // Beta Create derives a per-request client via WithOptions (max_tokens-based
        // timeout); the derived options must not rebuild the handler chain over the
        // already-attached handlers on subsequent requests.
        await client.Beta.Messages.Create(parameters, TestContext.Current.CancellationToken);
        await client.Beta.Messages.Create(parameters, TestContext.Current.CancellationToken);

        Assert.Equal(2, calls);
    }

    [Fact]
    public void AttachedHandler_Throws()
    {
        var handler = new RecordingHandler([], "outer") { InnerHandler = new HttpClientHandler() };

        Assert.Throws<ArgumentException>(() => new AnthropicClient() { Handlers = [handler] });
    }

    [Fact]
    public async Task RequestSentByHandler_IsRetriedOnItsOwn()
    {
        var sent = new List<HttpRequestMessage>();
        var handlers = new List<DelegatingHandler>
        {
            Handler.Create(
                async (request, next, cancellationToken) =>
                {
                    var call = ApiCall.From(request)!;
                    await next(request, cancellationToken);
                    call.StopRetries();
                    var response = await call.Send(
                        () => new(HttpMethod.Post, request.RequestUri),
                        next,
                        cancellationToken
                    );
                    return response.RawMessage;
                }
            ),
            Handler.Create(
                (request, _, _) =>
                {
                    sent.Add(request);
                    if (sent.Count == 3)
                    {
                        ApiCall.From(request)?.StopRetries();
                    }
                    return request.Method == HttpMethod.Get
                        ? Task.FromResult(new HttpResponseMessage())
                        : throw new IOException();
                }
            ),
        };

        AnthropicClient client = new() { Handlers = handlers, MaxRetries = 2 };

        await Assert.ThrowsAsync<IOException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal(["GET", "POST", "POST"], sent.ConvertAll(request => request.Method.Method));
        Assert.Equal("1", Assert.Single(sent[2].Headers.GetValues("x-stainless-retry-count")));
    }

#if !NET
    [Theory]
    [InlineData(2, int.MaxValue)]
    [InlineData(10, 10)]
    public async Task DefaultHttpClient_RemovesOnlyTheDefaultConnectionLimit(int before, int after)
    {
        // .NET Framework limits a remote host to 2 by default, but not a local one.
        var servicePoint = ServicePointManager.FindServicePoint(new Uri("http://localhost"));
        servicePoint.ConnectionLimit = before;

        AnthropicClient client = new() { MaxRetries = 0 };

        // The handler sets the limit before it connects, so it doesn't matter if the request fails.
        await Record.ExceptionAsync(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal(after, servicePoint.ConnectionLimit);
    }

    sealed class RecordingProxy : IWebProxy
    {
        public static readonly Uri Proxied = new("http://proxied.invalid");

        public int? CallingThread;
        public int Lookups;
        public int LookupsOnCallingThread;

        public ICredentials? Credentials { get; set; }

        // Other tests run at the same time, so only this test's host goes through the proxy.
        public bool IsBypassed(Uri host) => host.Host != Proxied.Host;

        public Uri GetProxy(Uri destination)
        {
            Lookups++;
            if (CallingThread == Environment.CurrentManagedThreadId)
            {
                LookupsOnCallingThread++;
            }
            return new("http://127.0.0.1:1");
        }
    }

    [Fact]
    public async Task DefaultHttpClient_DoesNotLookUpTheProxyOnTheCallingThread()
    {
        AnthropicClient client = new();
        RecordingProxy proxy = new();
        var previous = WebRequest.DefaultWebProxy;
        WebRequest.DefaultWebProxy = proxy;
        try
        {
            // Only the first request runs the check.
            for (var i = 0; i < 2; i++)
            {
                proxy.CallingThread = Environment.CurrentManagedThreadId;
                var response = client.HttpClient.GetAsync(
                    RecordingProxy.Proxied,
                    TestContext.Current.CancellationToken
                );
                proxy.CallingThread = null;

                // Nothing listens at the proxy's address, so the request fails after the lookup.
                await Record.ExceptionAsync(() => response);
            }
        }
        finally
        {
            WebRequest.DefaultWebProxy = previous;
        }

        Assert.NotEqual(0, proxy.Lookups);
        Assert.Equal(0, proxy.LookupsOnCallingThread);
    }
#endif
}
