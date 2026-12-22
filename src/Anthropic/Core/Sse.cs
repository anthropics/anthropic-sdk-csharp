using System;
using System.Collections.Generic;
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
    internal static IAsyncEnumerable<T> Enumerate<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default
    ) => Enumerate<T>(response, null, cancellationToken: cancellationToken);

    internal static async IAsyncEnumerable<T> Enumerate<T>(
        HttpResponseMessage response,
        TimeSpan? idleTimeout,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        if (response.Content is LazySseBody { Source: LazySseBody.ITimedSource source })
        {
            source.IdleTimeout = idleTimeout;
            idleTimeout = Timeout.InfiniteTimeSpan;
        }

        using var stream = await ResponseStream
            .Open(response, idleTimeout, cancellationToken)
            .ConfigureAwait(false);

        await foreach (var item in SseParser.Create(stream).EnumerateAsync(cancellationToken))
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
}
