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

    /// <summary>Returns the parsed response. Reading the body is a part of each attempt.</summary>
    internal Task<T> Read(CancellationToken cancellationToken) =>
        this._client.Execute(this._request, this._read, cancellationToken);
}

internal static class ClientExtensions
{
    // An extension, because .NET Standard 2.0 has no interface methods with a default body.
    internal static async Task<T> Execute<P, T>(
        this IAnthropicClientWithRawResponse client,
        HttpRequest<P> request,
        Func<HttpResponse, CancellationToken, Task<T>> read,
        CancellationToken cancellationToken
    )
        where P : ParamsBase
    {
        if (client is AnthropicClientWithRawResponse sdkClient)
        {
            return await sdkClient.Execute(request, read, cancellationToken).ConfigureAwait(false);
        }

        var rawResponse = await client.Execute(request, cancellationToken).ConfigureAwait(false);
        using HttpResponse<T> response = new(rawResponse, (token) => read(rawResponse, token));
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}
