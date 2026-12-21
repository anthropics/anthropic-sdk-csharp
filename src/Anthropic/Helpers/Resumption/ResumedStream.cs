using System;
using System.Collections.Generic;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Helpers.Fallbacks;

namespace Anthropic.Helpers.Resumption;

internal sealed class ResumedStream(
    ResumedTurn turn,
    HttpResponse first,
    Func<CancellationToken, Task<HttpResponse>> resume
) : SplicedBody(first.RawMessage), LazySseBody.ITimedSource
{
    public TimeSpan? IdleTimeout { private get; set; } = Timeout.InfiniteTimeSpan;

    /// <inheritdoc/>
    public override async IAsyncEnumerable<byte[]> Chunks(
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        await foreach (var streamEvent in Read(first).ResumeWith(turn, Next).ConfigureAwait(false))
        {
            yield return WireShape.Emit(streamEvent);
        }

        async Task<StreamedResponse?> Next()
        {
            CloseCurrentResponse();
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                ClosedToken
            );
            var response = await resume(cts.Token).ConfigureAwait(false);
            return TryRead(response.RawMessage) ? Read(response) : null;
        }

        StreamedResponse Read(HttpResponse response) =>
            new(response.RequestID, Events(response, cancellationToken));
    }

    async IAsyncEnumerable<JsonObject> Events(
        HttpResponse response,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using var stream = await ResponseStream
            .Open(response.RawMessage, IdleTimeout, cancellationToken)
            .ConfigureAwait(false);
        await foreach (
            var item in SseParser
                .Create(stream)
                .EnumerateAsync(cancellationToken)
                .ConfigureAwait(false)
        )
        {
            if (item.EventType == "error")
            {
                var error = WrappedJsonSerializer.ParseOrDefault(item.Data);
                throw new AnthropicSseException(
                    AnthropicServiceException.FormatMessage(
                        null,
                        error,
                        item.Data,
                        response.RequestID,
                        response.RawMessage.RequestMessage?.RequestUri?.AbsolutePath
                    )
                )
                {
                    Body = error,
                    EventData = item.Data,
                };
            }
            var isNamed = !ReferenceEquals(item.EventType, default(SseItem<string>).EventType);
            if (item.EventType == "ping")
            {
                yield return new() { ["type"] = "ping" };
            }
            else if (isNamed && item.Data.Length > 0)
            {
                yield return JsonNodes.ParseObject(item.Data)
                    ?? throw new AnthropicInvalidDataException("Event must be a JSON object");
            }
        }
    }
}
