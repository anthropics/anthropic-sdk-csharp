using System.Collections.Generic;
using System.Linq;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Helpers.Threads;

/// <summary>The events of a streamed reply from <c>message_start</c> on.</summary>
internal sealed class StreamedReply(BetaRawMessageStartEvent start)
{
    readonly List<BetaRawMessageStreamEvent> _content = [];
    readonly List<BetaRawMessageDeltaEvent> _deltas = [];

    /// <summary>Whether the reply stopped with a refusal, which shows before <c>message_stop</c>.</summary>
    internal bool IsRefusal =>
        _deltas.Any(delta => delta.Delta.StopReason?.Value() == BetaStopReason.Refusal);

    /// <summary>Returns the whole reply when the event is its <c>message_stop</c>.</summary>
    internal BetaMessage? Add(BetaRawMessageStreamEvent streamEvent)
    {
        switch (streamEvent.Value)
        {
            case BetaRawMessageDeltaEvent delta:
                _deltas.Add(delta);
                break;
            case BetaRawMessageStopEvent:
                return BetaMessageContentAggregator.Build(start, _content, _deltas);
            case BetaRawContentBlockStartEvent:
            case BetaRawContentBlockDeltaEvent:
            case BetaRawContentBlockStopEvent:
                _content.Add(streamEvent);
                break;
        }

        return null;
    }

    /// <summary>
    /// The part worth keeping when the stream ended early: the content blocks that finished, and
    /// the text of a text block that did not. Any other unfinished block is left out, because its
    /// input or signature is incomplete. <c>null</c> when nothing is left.
    /// </summary>
    internal BetaMessage? Partial()
    {
        // Overlapping blocks can stop in either order. Only text with content is worth
        // replaying before its own stop. The aggregator handles stops marked incomplete.
        HashSet<long> unfinished = [];
        foreach (var streamEvent in _content)
        {
            switch (streamEvent.Value)
            {
                case BetaRawContentBlockStartEvent block
                    when block.ContentBlock.Value is not BetaTextBlock { Text.Length: > 0 }:
                    unfinished.Add(block.Index);
                    break;
                case BetaRawContentBlockDeltaEvent delta
                    when delta.Delta.Value is BetaTextDelta { Text.Length: > 0 }:
                    unfinished.Remove(delta.Index);
                    break;
                case BetaRawContentBlockStopEvent stop:
                    unfinished.Remove(stop.Index);
                    break;
            }
        }

        var reply = BetaMessageContentAggregator.Build(
            start,
            _content.Where(e => e.Index is long index && !unfinished.Contains(index)),
            _deltas
        );
        return reply.Content.Count == 0 ? null : reply;
    }
}
