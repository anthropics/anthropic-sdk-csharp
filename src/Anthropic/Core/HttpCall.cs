using System;
using System.Threading;
using System.Threading.Tasks;

namespace Anthropic.Core;

/// <summary>
/// A call that is still to be made: what to send, and how to read the response.
/// </summary>
internal sealed class HttpCall<P, T>
    where P : ParamsBase
{
    readonly IAnthropicClientWithRawResponse _client;
    readonly HttpRequest<P> _request;
    readonly Func<HttpResponse, CancellationToken, Task<T>> _read;

    internal HttpCall(
        IAnthropicClientWithRawResponse client,
        HttpRequest<P> request,
        Func<HttpResponse, CancellationToken, Task<T>> read
    )
    {
        _client = client;
        _request = request;
        _read = read;
    }

    /// <summary>Returns the response with its body unread.</summary>
    internal async Task<HttpResponse<T>> Send(CancellationToken cancellationToken)
    {
        var response = await this
            ._client.Execute(this._request, cancellationToken)
            .ConfigureAwait(false);
        return new(response, (token) => this._read(response, token));
    }

    /// <summary>Returns the parsed response.</summary>
    internal async Task<T> Read(CancellationToken cancellationToken)
    {
        using var response = await this.Send(cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}
