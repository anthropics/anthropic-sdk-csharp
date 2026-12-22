using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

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
            await foreach (var received in response.Events.ConfigureAwait(false))
            {
                foreach (var streamEvent in part.Feed(received))
                {
                    yield return streamEvent;
                }
                if (part.Resumes)
                {
                    break;
                }
            }
            if (!part.Resumes)
            {
                foreach (var streamEvent in part.Ending())
                {
                    yield return streamEvent;
                }
                yield break;
            }
            heldStop = part.HeldStop;
        }
    }
}
