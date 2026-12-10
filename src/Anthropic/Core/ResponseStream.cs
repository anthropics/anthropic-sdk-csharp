using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Exceptions;

namespace Anthropic.Core;

/// <summary>
/// A response's body, which raises the connection error when the connection drops while the
/// body is read, and a timeout when the body sends nothing for too long.
/// </summary>
sealed class ResponseStream : Stream
{
    readonly Stream _body;
    readonly Uri? _requestUri;
    readonly TimeSpan _idleTimeout;
    readonly CancellationToken _cancellationToken;
    readonly CancellationTokenSource? _timeout;

#if !NET
    Task? _canceled;
    byte[]? _spareBuffer;
#endif

    ResponseStream(
        Stream body,
        Uri? requestUri,
        TimeSpan idleTimeout,
        CancellationToken cancellationToken
    )
    {
        this._body = body;
        this._requestUri = requestUri;
        this._idleTimeout = idleTimeout;
        this._cancellationToken = cancellationToken;
        if (idleTimeout != Timeout.InfiniteTimeSpan)
        {
            // A body can keep the token of its first read, so every read gets the same one.
            this._timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }
    }

    internal static async Task<Stream> Open(
        HttpResponseMessage response,
        TimeSpan? idleTimeout,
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
            return body.CanSeek
                ? body
                : new ResponseStream(
                    body,
                    requestUri,
                    idleTimeout ?? TimeSpan.FromMinutes(5),
                    cancellationToken
                );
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
            return this._timeout is { } timeout
                ? await this.BeforeTimeout(
                        this._body.ReadAsync(buffer, timeout.Token).AsTask(),
                        timeout
                    )
                    .ConfigureAwait(false)
                : await this._body.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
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
            if (this._timeout is not { } timeout)
            {
                return await this
                    ._body.ReadAsync(buffer, offset, count, cancellationToken)
                    .ConfigureAwait(false);
            }

            // A read that ignores its token can still write to its buffer after the timeout, so
            // only the buffer of a read that finished is used again.
            count = Math.Min(count, 8192);
            var bytes = this._spareBuffer?.Length >= count ? this._spareBuffer : new byte[count];
            this._spareBuffer = null;
            var read = await this.BeforeTimeout(
                    this._body.ReadAsync(bytes, 0, count, timeout.Token),
                    timeout
                )
                .ConfigureAwait(false);
            Array.Copy(bytes, 0, buffer, offset, read);
            this._spareBuffer = bytes;
            return read;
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

    async Task<int> BeforeTimeout(Task<int> read, CancellationTokenSource timeout)
    {
        timeout.CancelAfter(this._idleTimeout);
        try
        {
#if !NET
            var canceled = this._canceled ??= Task.Delay(Timeout.InfiniteTimeSpan, timeout.Token);
            if (await Task.WhenAny(read, canceled).ConfigureAwait(false) == canceled)
            {
                // Nothing awaits this read any more, so its failure is observed here.
                _ = read.ContinueWith(
                    task => task.Exception,
                    TaskContinuationOptions.OnlyOnFaulted
                );
                await canceled.ConfigureAwait(false);
            }
#endif

            return await read.ConfigureAwait(false);
        }
        catch (OperationCanceledException e)
            when (timeout.IsCancellationRequested
                && !this._cancellationToken.IsCancellationRequested
            )
        {
            throw new TaskCanceledException(
                string.Format(
                    "The stream was canceled because it sent nothing for the configured idle timeout of {0}.",
                    this._idleTimeout
                ),
                new TimeoutException(e.Message, e)
            );
        }
        finally
        {
            timeout.CancelAfter(Timeout.InfiniteTimeSpan);
        }
    }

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
            this._timeout?.Dispose();
        }
        base.Dispose(disposing);
    }
}
