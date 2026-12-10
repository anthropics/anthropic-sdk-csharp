using System;
using System.Collections.Generic;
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

    record class UploadParams : ParamsBase
    {
        public UploadParams(BinaryContent file)
        {
            File = file;
        }

        public BinaryContent File { get; }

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

        internal override HttpContent? BodyContent() =>
            MultipartJsonSerializer.Serialize(new Dictionary<string, object> { { "file", File } });

        internal override bool IsBodyRepeatable() => File.IsRepeatable;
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

    sealed class UnreadableStream : Stream
    {
        public IOException ReadFailure { get; } = new("unreadable");

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] _buffer, int _offset, int _count)
        {
            throw ReadFailure;
        }

        public override void Flush() => throw new NotSupportedException();

        public override long Seek(long _offset, SeekOrigin _origin) =>
            throw new NotSupportedException();

        public override void SetLength(long _value) => throw new NotSupportedException();

        public override void Write(byte[] _buffer, int _offset, int _count) =>
            throw new NotSupportedException();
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

    [Fact]
    public async Task Message_OfUnreadableUploadStream_HasNoHostOrCause()
    {
        var stream = new UnreadableStream();

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Returns<HttpRequestMessage, CancellationToken>(
                async (req, ct) =>
                {
                    await req.Content!.ReadAsStringAsync(
#if NET
                        ct
#endif
                    );
                    return new HttpResponseMessage();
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
                new HttpRequest<UploadParams>
                {
                    Method = HttpMethod.Post,
                    Params = new(new BinaryContent { Stream = stream }),
                },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal("I/O exception", exception.Message);
        Assert.Same(stream.ReadFailure, exception.InnerException.InnerException);
    }

    [Fact]
    public async Task Message_OfRefusedStreamUpload_HasHostAndCause()
    {
        var cause = new HttpRequestException("outer", new SocketException());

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
                new HttpRequest<UploadParams>
                {
                    Method = HttpMethod.Post,
                    Params = new(new BinaryContent { Stream = new MemoryStream() }),
                },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(
            $"Connection to localhost failed: {cause.GetBaseException().Message}",
            exception.Message
        );
    }

    [Fact]
    public async Task Message_OfFailedWriteOfStreamUpload_HasHostAndInnermostCause()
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
                new HttpRequest<UploadParams>
                {
                    Method = HttpMethod.Post,
                    Params = new(new BinaryContent { Stream = new MemoryStream() }),
                },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(
            $"Connection to localhost failed: {cause.GetBaseException().Message}",
            exception.Message
        );
    }

    [Fact]
    public async Task Message_OfCutConnectionWithoutUploadStream_HasHostAndCause()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ThrowsAsync(new HttpRequestException("outer", new IOException("cut")));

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

        Assert.Equal("Connection to localhost failed: cut", exception.Message);
    }

    [Theory]
    [InlineData(
        "https://example.com/something?key=value",
        "Connection to example.com failed: reset"
    )]
    [InlineData(
        "https://example.com:8443/something",
        "Connection to example.com:8443 failed: reset"
    )]
    [InlineData(
        "https://user:password@example.com/something",
        "Connection to example.com failed: reset"
    )]
    [InlineData("something", "Connection failed: reset")]
    [InlineData(null, "Connection failed: reset")]
    public async Task Message_OfUnreadableBody_HasHostOfAbsoluteUrlAndNetworkCause(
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
                new HttpResponseMessage()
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

    [Fact]
    public async Task UnreadableErrorBody_ThrowsExceptionOfStatus()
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
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new UnreadableContent(),
                }
            );

        AnthropicClient client = new()
        {
            HttpClient = new HttpClient(handlerMock.Object),
            MaxRetries = 0,
        };

        var exception = await Assert.ThrowsAnyAsync<AnthropicApiException>(async () =>
        {
            using var response = await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            );
            await response.Deserialize<JsonElement>(TestContext.Current.CancellationToken);
        });

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ReadingBody_OfDroppedConnection_ThrowsIOException(bool asStream)
    {
        using var response = new HttpResponse
        {
            RawMessage = new() { Content = new StreamContent(new UnreadableStream()) },
        };

        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            if (asStream)
            {
                using var stream = await response.ReadAsStream(
                    TestContext.Current.CancellationToken
                );
                await stream.CopyToAsync(Stream.Null, 1024, TestContext.Current.CancellationToken);
            }
            else
            {
                await response.ReadAsString(TestContext.Current.CancellationToken);
            }
        });
    }
}
