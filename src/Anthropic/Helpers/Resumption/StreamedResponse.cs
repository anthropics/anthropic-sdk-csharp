using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Anthropic.Exceptions;

namespace Anthropic.Helpers.Resumption;

internal sealed record StreamedResponse(string? RequestID, IAsyncEnumerable<JsonObject> Events)
{
    internal async IAsyncEnumerable<JsonObject> ResumeWith(
        ResumedTurn turn,
        Func<Task<StreamedResponse?>> resume
    )
    {
        JsonObject? heldStop = null;
        for (var response = this; response != null; response = await resume().ConfigureAwait(false))
        {
            StreamPart part = new(turn, heldStop, response.RequestID);
            ExceptionDispatchInfo? readError = null;
            var events = response.Events.GetAsyncEnumerator();
            await using (events.ConfigureAwait(false))
            {
                while (!part.Resumes)
                {
                    try
                    {
                        if (!await events.MoveNextAsync().ConfigureAwait(false))
                        {
                            break;
                        }
                    }
                    catch (AnthropicIOException e)
                    {
                        // Deliver the events held for message_stop before surfacing the disconnect.
                        readError = ExceptionDispatchInfo.Capture(e);
                        break;
                    }
                    foreach (var streamEvent in part.Feed(events.Current))
                    {
                        yield return streamEvent;
                    }
                }
            }
            if (!part.Resumes)
            {
                foreach (var streamEvent in part.Ending())
                {
                    yield return streamEvent;
                }
                readError?.Throw();
                yield break;
            }
            heldStop = part.HeldStop;
        }
    }
}
