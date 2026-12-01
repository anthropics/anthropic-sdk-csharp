using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic;
using Anthropic.Core;
using Anthropic.Exceptions;
using Moq;
using Moq.Protected;

namespace Anthropic.Tests;

public class IOExceptionTest : TestBase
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
            return new Uri("http://localhost/something?query=value");
        }
    }

    sealed class UnreadableContent : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream _stream, TransportContext? _context)
        {
            return Task.FromException(
                new IOException("reset", new InvalidOperationException("not a network failure"))
            );
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    [Fact]
    public async Task Message_OfFailedSend_HasHostAndInnermostCause()
    {
        var cause = new HttpRequestException(
            "outer",
            new IOException("middle", new SocketException())
        );

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ThrowsAsync(cause);

        AnthropicClient client = new()
        {
            HttpClient = new HttpClient(handlerMock.Object),
            MaxRetries = 0,
        };

        var exception = await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            using var response = await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(
            $"Connection to localhost failed: {cause.GetBaseException().Message}",
            exception.Message
        );
        Assert.Same(cause, exception.InnerException);
    }

    [Fact]
    public async Task Message_OfFailedProxyTunnel_HasProxyHostWithoutCredentials()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ThrowsAsync(
                new HttpRequestException(
                    "The proxy tunnel request to proxy 'http://user:pass@proxy.example.com:8080/' failed with status code '407'."
                )
            );

        AnthropicClient client = new()
        {
            HttpClient = new HttpClient(handlerMock.Object),
            MaxRetries = 0,
        };

        var exception = await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            using var response = await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(
            "Connection to localhost failed: The proxy tunnel request to proxy 'http://proxy.example.com:8080/' failed with status code '407'.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(
        HttpStatusCode.BadRequest,
        "https://example.com/something?key=value",
        "Connection to example.com failed: reset"
    )]
    [InlineData(
        HttpStatusCode.BadRequest,
        "https://example.com:8443/something",
        "Connection to example.com:8443 failed: reset"
    )]
    [InlineData(
        HttpStatusCode.BadRequest,
        "https://user:password@example.com/something",
        "Connection to example.com failed: reset"
    )]
    [InlineData(HttpStatusCode.BadRequest, "something", "Connection failed: reset")]
    [InlineData(HttpStatusCode.OK, null, "Connection failed: reset")]
    public async Task Message_OfUnreadableBody_HasHostOfAbsoluteUrlAndNetworkCause(
        HttpStatusCode statusCode,
        string? requestUrl,
        string expectedMessage
    )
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
                new HttpResponseMessage(statusCode)
                {
                    Content = new UnreadableContent(),
                    RequestMessage =
                        requestUrl == null
                            ? null
                            : new HttpRequestMessage(HttpMethod.Get, requestUrl),
                }
            );

        AnthropicClient client = new()
        {
            HttpClient = new HttpClient(handlerMock.Object),
            MaxRetries = 0,
        };

        var exception = await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            using var response = await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(expectedMessage, exception.Message);
    }
}
