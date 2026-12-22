using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Helpers;

/// <summary>
/// The aggregation model for a stream of <see cref="BetaRawContentBlockDeltaEvent"/>
///
/// <para>A block that was cut off is not in <see cref="BetaMessage.Content"/>. It is in
/// <see cref="BetaMessage.IncompleteContent"/> if its type has an incomplete form.</para>
/// </summary>
public sealed class BetaMessageContentAggregator
    : SseAggregator<BetaRawMessageStreamEvent, BetaMessage>
{
    protected override BetaMessage GetResult(
        IReadOnlyDictionary<FilterResult, IList<BetaRawMessageStreamEvent>> messages
    )
    {
        var startMessage =
            messages[FilterResult.StartMessage]
                .Select(e => e.Value)
                .OfType<BetaRawMessageStartEvent>()
                .FirstOrDefault()
            ?? throw new AnthropicInvalidDataException("start message not yet received");
        var endMessage =
            messages[FilterResult.EndMessage]
                .Select(e => e.Value)
                .OfType<BetaRawMessageStopEvent>()
                .FirstOrDefault()
            ?? throw new AnthropicInvalidDataException("stop message not yet received");

        return Build(
            startMessage,
            messages[FilterResult.Content],
            messages.TryGetValue(FilterResult.Delta, out var deltaEvents)
                ? deltaEvents.Select(e => e.Value).OfType<BetaRawMessageDeltaEvent>()
                : []
        );
    }

    /// <summary>
    /// Builds the message that <paramref name="contentEvents"/> and <paramref name="deltas"/>
    /// add up to. It does not need a <c>message_stop</c>, so it also builds the part of a reply
    /// that arrived before a stream ended.
    /// </summary>
    internal static BetaMessage Build(
        BetaRawMessageStartEvent startMessage,
        IEnumerable<BetaRawMessageStreamEvent> contentEvents,
        IEnumerable<BetaRawMessageDeltaEvent> deltas
    )
    {
        // The block after an incomplete one reuses its index.
        List<BetaRawMessageStreamEvent> kept = [];
        List<BetaRawMessageStreamEvent>? incomplete = null;
        foreach (var streamEvent in contentEvents)
        {
            kept.Add(streamEvent);
            if (streamEvent.Value is BetaRawContentBlockStartEvent)
            {
                incomplete = null;
            }
            else if (streamEvent.Value is BetaRawContentBlockStopEvent { Incomplete: true } stop)
            {
                incomplete = kept.FindAll(e => e.Index == stop.Index);
                kept.RemoveAll(e => e.Index == stop.Index);
            }
        }

        var content = kept.GroupBy(e => e.Index);
        var contentBlocks = new List<BetaContentBlock>();
        var model = startMessage.Message.Model;
        foreach (var item in content)
        {
            var mergedBlock = MergeBlock(item);
            contentBlocks.Add(mergedBlock);

            // The final hop's fallback block names the model that served the response —
            // keeps the aggregated message consistent with the relabeled non-streaming message.
            if (mergedBlock.Value is BetaFallbackBlock fallbackBlock)
            {
                model = fallbackBlock.To.Model;
            }
        }

        var stopSequence = startMessage.Message.StopSequence;
        var stopReason = startMessage.Message.StopReason;
        var stopDetails = startMessage.Message.StopDetails;
        var container = startMessage.Message.Container;
        var contextManagement = startMessage.Message.ContextManagement;
        var inputTransformations = startMessage.Message.InputTransformations;
        var usage = startMessage.Message.Usage;

        // message_delta usage counters are cumulative whole-message totals, so overwrite
        // rather than add; the optional ones are omitted when they don't apply and must
        // then leave the message_start values in place.
        {
            foreach (var delta in deltas)
            {
                stopReason = delta.Delta.StopReason;
                stopSequence = delta.Delta.StopSequence;
                stopDetails = delta.Delta.StopDetails;

                if (delta.Delta.Container != null)
                {
                    container = delta.Delta.Container;
                }

                // context_management is a sibling of delta/usage on the event, and is
                // only ever sent here — message_start never carries it.
                if (delta.ContextManagement != null)
                {
                    contextManagement = delta.ContextManagement;
                }

                // input_transformations is re-sent on the event only after a mid-stream
                // model fallback; when absent the message_start list stands.
                if (delta.InputTransformations != null)
                {
                    inputTransformations = delta.InputTransformations;
                }

                usage = BetaUsage.FromRawUnchecked(StreamedFields.MergeUsage(usage, delta.Usage));
            }
        }

        // Start from the message_start message so fields that are never re-sent
        // (service_tier, cache_creation, inference_geo, speed, ...) survive untouched.
        var result = startMessage.Message with
        {
            Content = [.. contentBlocks],
            Container = container,
            ContextManagement = contextManagement,
            IncompleteContent =
                incomplete == null
                    ? startMessage.Message.IncompleteContent
                    : ToIncompleteContent(incomplete),
            Model = model,
            StopDetails = stopDetails,
            StopReason = stopReason,
            StopSequence = stopSequence,
            Usage = usage,
        };

        // The init accessor writes an explicit `null` into the raw data; the server omits
        // the key entirely when the beta is off, so only set it when a list was streamed.
        return inputTransformations == null
            ? result
            : result with
            {
                InputTransformations = inputTransformations,
            };
    }

    private static List<BetaIncompleteContentBlock> ToIncompleteContent(
        List<BetaRawMessageStreamEvent> events
    )
    {
        var block = MergeBlock(events);
        var item = JsonObject.Create(block.Json) ?? [];
        item["type"] = $"incomplete_{block.Type.Raw()}";
        switch (block.Value)
        {
            case BetaTextBlock text:
                if (text.Citations is null or { Count: 0 })
                {
                    item["citations"] = null;
                }
                break;
            case BetaThinkingBlock:
                item.Remove("signature");
                break;
            case BetaToolUseBlock or BetaServerToolUseBlock or BetaMcpToolUseBlock:
                item["tool_use_id"] = item["id"]?.DeepClone();
                item["partial_json"] = string.Concat(
                    Deltas<BetaInputJsonDelta>(events).Select(d => d.PartialJson)
                );
                item.Remove("id");
                item.Remove("input");
                break;
            default:
                return [];
        }

        return [item.Deserialize<BetaIncompleteContentBlock>(ModelBase.SerializerOptions)!];
    }

    private static IEnumerable<TDelta> Deltas<TDelta>(
        IEnumerable<BetaRawMessageStreamEvent> events
    ) =>
        events
            .Select(e => e.Value)
            .OfType<BetaRawContentBlockDeltaEvent>()
            .Select(e => e.Delta.Value)
            .OfType<TDelta>();

    private static BetaContentBlock MergeBlock(IEnumerable<BetaRawMessageStreamEvent> events)
    {
        var contentBlock =
            events
                .Select(e => e.Value)
                .OfType<BetaRawContentBlockStartEvent>()
                .FirstOrDefault()
                ?.ContentBlock
            ?? throw new AnthropicInvalidDataException("start content message not yet received");

        string StringJoinHelper<T>(
            string source,
            IEnumerable<T> sources,
            Func<T, string> expression
        )
        {
            return string.Join(null, (string[])[source, .. sources.Select(expression)]);
        }

        IEnumerable<TDelta> Of<TDelta>()
        {
            return Deltas<TDelta>(events);
        }

        IEnumerable<string> PartialJsons()
        {
            return Of<BetaInputJsonDelta>().Select(d => d.PartialJson);
        }

        // Merge the content/encrypted_content carried by compaction_delta events; the start block
        // leaves both null until the deltas arrive.
        string? MergeCompaction(
            string? seed,
            Func<BetaCompactionContentBlockDelta, string?> selector
        )
        {
            var parts = new List<string>();
            if (seed != null)
            {
                parts.Add(seed);
            }
            foreach (var delta in Of<BetaCompactionContentBlockDelta>())
            {
                var value = selector(delta);
                if (value != null)
                {
                    parts.Add(value);
                }
            }
            return parts.Count == 0 ? null : string.Concat(parts);
        }

        // Start from the wire block so `citations` stays exactly as the server sent it (usually
        // absent) unless citation deltas arrive; a re-sent turn then matches the original bytes.
        BetaTextBlock MergeText(BetaTextBlock start)
        {
            var merged = start with
            {
                Text = StringJoinHelper(start.Text, Of<BetaTextDelta>(), e => e.Text),
            };
            var citations = Of<BetaCitationsDelta>()
                .Select(e =>
                    e.Citation.Json.Deserialize<BetaTextCitation>(ModelBase.SerializerOptions)!
                )
                .ToList();
            return citations.Count == 0
                ? merged
                : merged with
                {
                    Citations = [.. (start.Citations ?? []), .. citations],
                };
        }

        // Assigning null through the init accessor writes an explicit `null` into the wire JSON, so
        // a field the server left out of the start block stays out unless a delta filled it in.
        BetaCompactionBlock MergeCompactionBlock(BetaCompactionBlock start)
        {
            var content = MergeCompaction(start.Content, d => d.Content);
            var encryptedContent = MergeCompaction(start.EncryptedContent, d => d.EncryptedContent);
            var merged = content == null ? start : start with { Content = content };
            return encryptedContent == null
                ? merged
                : merged with
                {
                    EncryptedContent = encryptedContent,
                };
        }

        return contentBlock.Value switch
        {
            BetaTextBlock textBlock => MergeText(textBlock),
            BetaThinkingBlock thinkingBlock => thinkingBlock with
            {
                Signature = StringJoinHelper(
                    thinkingBlock.Signature,
                    Of<BetaSignatureDelta>(),
                    e => e.Signature
                ),
                Thinking = StringJoinHelper(
                    thinkingBlock.Thinking,
                    Of<BetaThinkingDelta>(),
                    e => e.Thinking
                ),
            },
            BetaToolUseBlock block => StreamedToolInput.WithMergedInput(
                block,
                PartialJsons(),
                BetaToolUseBlock.FromRawUnchecked
            ),
            BetaServerToolUseBlock block => StreamedToolInput.WithMergedInput(
                block,
                PartialJsons(),
                BetaServerToolUseBlock.FromRawUnchecked
            ),
            BetaMcpToolUseBlock block => StreamedToolInput.WithMergedInput(
                block,
                PartialJsons(),
                BetaMcpToolUseBlock.FromRawUnchecked
            ),
            BetaCompactionBlock compactionBlock => MergeCompactionBlock(compactionBlock),
            _ => StreamedFields
                .MergeBlock(
                    contentBlock.Json,
                    events
                        .Select(e => e.Value)
                        .OfType<BetaRawContentBlockDeltaEvent>()
                        .Select(e => e.Delta.Json)
                )
                .Deserialize<BetaContentBlock>(ModelBase.SerializerOptions)!,
        };
    }

    protected override FilterResult Filter(BetaRawMessageStreamEvent message) =>
        message.Value switch
        {
            BetaRawContentBlockStartEvent _ => FilterResult.Content,
            BetaRawContentBlockStopEvent _ => FilterResult.Content,
            BetaRawContentBlockDeltaEvent _ => FilterResult.Content,
            BetaRawMessageDeltaEvent => FilterResult.Delta,
            BetaRawMessageStartEvent => FilterResult.StartMessage,
            BetaRawMessageStopEvent _ => FilterResult.EndMessage,
            _ => FilterResult.Ignore,
        };
}
