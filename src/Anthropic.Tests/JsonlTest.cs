using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Tests;

public class JsonlTest : TestBase
{
    [Theory]
    [InlineData("{\"foo\":1}\n{\"foo\":2}\n")]
    [InlineData("{\"foo\":1}\n{\"foo\":2}")]
    public async Task Jsonl_Works(string lines)
    {
        var resp = new HttpResponseMessage() { Content = new StringContent(lines) };

        var items = new List<JsonElement>();
        await foreach (
            var item in Jsonl.Enumerate<JsonElement>(
                resp,
                null,
                TestContext.Current.CancellationToken
            )
        )
        {
            items.Add(item);
        }

        Assert.Equal(2, items.Count);
    }

    /// <summary>A body whose connection drops once what was received of it has been read.</summary>
    sealed class DroppedStream : Stream
    {
        readonly MemoryStream _received;

        public DroppedStream(string received)
        {
            this._received = new(Encoding.UTF8.GetBytes(received));
        }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = this._received.Read(buffer, offset, count);
            return read > 0 ? read : throw new IOException("Connection reset");
        }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    [Theory]
    [InlineData("{\"foo\":1}\n{\"foo\":2}\n")]
    [InlineData("{\"foo\":1}\n{\"foo\":2}\n{\"fo")]
    public async Task JsonlDroppedConnection_RaisesIOException(string received)
    {
        var resp = new HttpResponseMessage()
        {
            Content = new StreamContent(new DroppedStream(received)),
        };

        var items = new List<JsonElement>();
        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            await foreach (
                var item in Jsonl.Enumerate<JsonElement>(
                    resp,
                    null,
                    TestContext.Current.CancellationToken
                )
            )
            {
                items.Add(item);
            }
        });

        Assert.Equal(2, items.Count);
    }
}
