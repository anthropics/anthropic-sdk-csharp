using System.Collections.Generic;
using System.Net.Http;
using System.Threading;

namespace Anthropic.Core;

internal abstract class SplicedBody(HttpResponseMessage initialResponse) : LazySseBody.ISource
{
    readonly CancellationTokenSource _closed = new();

    HttpResponseMessage? _currentResponse = initialResponse;

    protected HttpResponseMessage InitialResponse { get; } = initialResponse;

    public HttpResponseMessage Response()
    {
        HttpResponseMessage response = new(InitialResponse.StatusCode)
        {
            ReasonPhrase = InitialResponse.ReasonPhrase,
            RequestMessage = InitialResponse.RequestMessage,
            Version = InitialResponse.Version,
        };
        foreach (var header in InitialResponse.Headers)
        {
            response.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        LazySseBody content = new(this);
        foreach (var header in RequestTemplate.Copy(InitialResponse.Content.Headers))
        {
            content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        response.Content = content;
        return response;
    }

    public bool Closed => _closed.IsCancellationRequested;

    protected CancellationToken ClosedToken => _closed.Token;

    public void Close()
    {
        _closed.Cancel();
        CloseCurrentResponse();
    }

    protected void CloseCurrentResponse() =>
        Interlocked.Exchange(ref _currentResponse, null)?.Dispose();

    protected bool TryRead(HttpResponseMessage response)
    {
        Interlocked.Exchange(ref _currentResponse, response);
        // Checked after the exchange, so that a concurrent close can't miss the response.
        if (Closed)
        {
            CloseCurrentResponse();
            return false;
        }
        return true;
    }

    /// <inheritdoc/>
    public abstract IAsyncEnumerable<byte[]> Chunks(CancellationToken cancellationToken);
}
