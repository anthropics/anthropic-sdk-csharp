using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Anthropic;
using Anthropic.Core;
using Anthropic.Models.Messages;
using Moq;
using Moq.Protected;

namespace Anthropic.Tests;

public class ResponseStreamTest : TestBase
{
    sealed class SilentStream : MemoryStream
    {
        public override bool CanSeek => false;

#if NET
        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return 0;
        }
#else
        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            // The body of a response ignores the token on .NET Framework.
            await Task.Delay(Timeout.InfiniteTimeSpan);
            return 0;
        }
#endif
    }

    IAnthropicClient SilentStreamClient(TimeSpan idleTimeout)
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
                new HttpResponseMessage() { Content = new StreamContent(new SilentStream()) }
            );

        return this.client.WithOptions(options =>
            options with
            {
                HttpClient = new HttpClient(handlerMock.Object),
                StreamIdleTimeout = idleTimeout,
            }
        );
    }

    [Fact]
    public async Task SilentSse_TimesOut()
    {
        var client = this.SilentStreamClient(TimeSpan.FromMilliseconds(10));

        var e = await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            await foreach (
                var _ in client.Messages.CreateStreaming(
                    new()
                    {
                        MaxTokens = 1024,
                        Messages = [new UserMessageParam("Hello, world")],
                        Model = Model.ClaudeOpus5_5,
                    },
                    TestContext.Current.CancellationToken
                )
            ) { }
        });

        Assert.IsType<TimeoutException>(e.InnerException);
    }

    [Fact]
    public async Task SilentJsonl_TimesOut()
    {
        var client = this.SilentStreamClient(TimeSpan.FromMilliseconds(10));

        var e = await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            await foreach (
                var _ in client.Messages.Batches.ResultsStreaming(
                    "message_batch_id",
                    new(),
                    TestContext.Current.CancellationToken
                )
            ) { }
        });

        Assert.IsType<TimeoutException>(e.InnerException);
    }

    [Fact]
    public async Task CanceledStream_DoesNotTimeOut()
    {
        var client = this.SilentStreamClient(TimeSpan.FromMinutes(1));
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        cts.CancelAfter(TimeSpan.FromMilliseconds(10));

        var e = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (
                var _ in client.Messages.CreateStreaming(
                    new()
                    {
                        MaxTokens = 1024,
                        Messages = [new UserMessageParam("Hello, world")],
                        Model = Model.ClaudeOpus5_5,
                    },
                    cts.Token
                )
            ) { }
        });

        Assert.IsNotType<TimeoutException>(e.InnerException);
    }

#if !NET
    sealed class RecordingStream : MemoryStream
    {
        public byte[]? LastBuffer;
        public bool Silent;
        byte[]? _timedOutBuffer;

        public RecordingStream(string text)
            : base(Encoding.UTF8.GetBytes(text)) { }

        public override bool CanSeek => false;

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            this.LastBuffer = buffer;
            if (this.Silent)
            {
                this._timedOutBuffer = buffer;
                return new TaskCompletionSource<int>().Task;
            }

            var read = this.Read(buffer, offset, count);
            // Stands in for the timed-out read writing to its buffer late.
            this._timedOutBuffer.AsSpan().Clear();
            return Task.FromResult(read);
        }
    }

    [Fact]
    public async Task Reads_ReuseBufferUntilOneTimesOut()
    {
        var body = new RecordingStream("abcdefghijkl");
        using var stream = await ResponseStream.Open(
            new HttpResponseMessage() { Content = new StreamContent(body) },
            TimeSpan.FromMilliseconds(10),
            TestContext.Current.CancellationToken
        );
        async Task<string> Read(int count)
        {
            var buffer = new byte[count];
            var read = await stream.ReadAsync(
                buffer,
                0,
                count,
                TestContext.Current.CancellationToken
            );
            return Encoding.UTF8.GetString(buffer, 0, read);
        }

        Assert.Equal("ab", await Read(2));
        Assert.Equal("cdef", await Read(4));
        var previous = body.LastBuffer;
        Assert.Equal("ghi", await Read(3));
        Assert.Same(previous, body.LastBuffer);

        body.Silent = true;
        await Assert.ThrowsAsync<TaskCanceledException>(() => Read(3));
        body.Silent = false;

        Assert.Equal("jkl", await Read(3));
    }
#endif
}
