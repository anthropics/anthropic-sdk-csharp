using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Exceptions;

namespace Anthropic.Core;

/// <summary>
/// A response's body, which raises the connection error when the connection drops while the
/// body is read.
/// </summary>
sealed class ResponseStream : Stream
{
    readonly Stream _body;
    readonly Uri? _requestUri;

    ResponseStream(Stream body, Uri? requestUri)
    {
        this._body = body;
        this._requestUri = requestUri;
    }

    internal static async Task<Stream> Open(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        var requestUri = response.RequestMessage?.RequestUri;
        try
        {
            var body = await response
                .Content.ReadAsStreamAsync(
#if NET
                    cancellationToken
#endif
                )
                .ConfigureAwait(false);
            // A body that can seek is in memory already.
            return body.CanSeek ? body : new ResponseStream(body, requestUri);
        }
        catch (HttpRequestException e)
        {
            throw new AnthropicIOException(requestUri, e);
        }
    }

    public override bool CanRead => this._body.CanRead;

    public override bool CanSeek => this._body.CanSeek;

    public override bool CanWrite => this._body.CanWrite;

    public override long Length => this._body.Length;

    public override long Position
    {
        get => this._body.Position;
        set => this._body.Position = value;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        try
        {
            return this._body.Read(buffer, offset, count);
        }
        catch (IOException e)
        {
            throw new AnthropicIOException(
                this._requestUri,
                new HttpRequestException(e.Message, e)
            );
        }
    }

#if NET
    public override Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    ) => this.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await this._body.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
        }
        catch (IOException e)
        {
            throw new AnthropicIOException(
                this._requestUri,
                new HttpRequestException(e.Message, e)
            );
        }
    }
#else
    public override async Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await this
                ._body.ReadAsync(buffer, offset, count, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (IOException e)
        {
            throw new AnthropicIOException(
                this._requestUri,
                new HttpRequestException(e.Message, e)
            );
        }
    }
#endif

    public override void Flush() => this._body.Flush();

    public override long Seek(long offset, SeekOrigin origin) => this._body.Seek(offset, origin);

    public override void SetLength(long value) => this._body.SetLength(value);

    public override void Write(byte[] buffer, int offset, int count) =>
        this._body.Write(buffer, offset, count);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            this._body.Dispose();
        }
        base.Dispose(disposing);
    }
}
