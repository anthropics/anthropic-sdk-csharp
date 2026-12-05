using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using Anthropic.Exceptions;

namespace Anthropic.Core;

static class Sse
{
    internal static async IAsyncEnumerable<T> Enumerate<T>(
        HttpResponseMessage response,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var stream = await response
            .Content.ReadAsStreamAsync(
#if NET
                cancellationToken
#endif
            )
            .ConfigureAwait(false);

        await foreach (
            var item in Read(
                SseParser.Create(stream).EnumerateAsync(cancellationToken),
                response.RequestMessage?.RequestUri,
                cancellationToken
            )
        )
        {
            switch (
                ReferenceEquals(item.EventType, default(SseItem<string>).EventType)
                    ? null
                    : item.EventType
            )
            {
                case "ping":
                case null:
                    continue;
                case "error":
                    throw new AnthropicSseException(
                        AnthropicServiceException.FormatMessage(
                            null,
                            WrappedJsonSerializer.ParseOrDefault(item.Data),
                            item.Data,
                            response.Headers.TryGetValues("request-id", out var requestIDValues)
                                ? Enumerable.FirstOrDefault(requestIDValues)
                                : null,
                            response.RequestMessage?.RequestUri?.AbsolutePath
                        )
                    )
                    {
                        Body = WrappedJsonSerializer.ParseOrDefault(item.Data),
                        EventData = item.Data,
                    };
                default:
                    if (item.Data.Length == 0)
                    {
                        continue;
                    }

                    T? message;
                    try
                    {
                        message = JsonSerializer.Deserialize<T>(
                            item.Data,
                            ModelBase.SerializerOptions
                        );
                    }
                    catch (JsonException e)
                    {
                        throw new AnthropicInvalidDataException(
                            $"Message must be of type {typeof(T).FullName}",
                            e
                        );
                    }
                    yield return message
                        ?? throw new AnthropicInvalidDataException("Message cannot be null");
                    break;
            }
        }
    }

    /// <summary>
    /// Yields the items, and raises the connection error when the connection drops part-way through
    /// the stream.
    /// </summary>
    static async IAsyncEnumerable<TItem> Read<TItem>(
        IAsyncEnumerable<TItem> items,
        Uri? requestUri,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var enumerator = items.GetAsyncEnumerator(cancellationToken);
        try
        {
            while (true)
            {
                bool hasNext;
                try
                {
                    hasNext = await enumerator.MoveNextAsync().ConfigureAwait(false);
                }
                catch (IOException e)
                {
                    throw new AnthropicIOException(
                        requestUri,
                        new HttpRequestException(e.Message, e)
                    );
                }
                if (!hasNext)
                {
                    yield break;
                }
                yield return enumerator.Current;
            }
        }
        finally
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }
    }
}
