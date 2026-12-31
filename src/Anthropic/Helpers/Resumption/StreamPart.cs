using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;
using static Anthropic.Core.JsonNodes;

namespace Anthropic.Helpers.Resumption;

internal sealed class StreamPart(ResumedTurn turn, JsonObject? heldStop, string? requestID)
{
    // Bytes take a fraction of the memory of parsed events.
    readonly List<byte[]> _received = [];
    readonly List<JsonObject> _tail = [];
    readonly JsonObject? _heldByLastResponse = heldStop;

    internal JsonObject? HeldStop { get; private set; } = heldStop;

    internal bool Resumes { get; private set; }

    internal IEnumerable<JsonObject> Feed(JsonObject streamEvent)
    {
        _received.Add(
            JsonSerializer.SerializeToUtf8Bytes(streamEvent, ModelBase.SerializerOptions)
        );
        if (streamEvent.ContainsKey("index"))
        {
            streamEvent["index"] = GetInt(streamEvent["index"]) + turn.ContentCount;
        }
        switch (GetString(streamEvent["type"]))
        {
            case "message_start":
                return turn.Resumed
                    ? [.. EventsOfWholeMessage(streamEvent["message"]!).SelectMany(Feed)]
                    : [streamEvent];
            case "message_delta":
                _tail.Add(streamEvent);
                return [];
            case "message_stop":
                Resumes = _tail.LastOrDefault() is { } messageDelta && StartResume(messageDelta);
                return Resumes ? [] : [.. Ending(), streamEvent];
            case "content_block_start":
                var continuesBlock =
                    HeldStop != null
                    && HeldStop == _heldByLastResponse
                    && GetString(streamEvent["content_block"]!["type"]) != "fallback";
                return continuesBlock ? [] : [.. Release(), streamEvent];
            case "content_block_delta":
                return HeldStop != null && GetBool(streamEvent["replayed"]) ? [] : [streamEvent];
            case "content_block_stop":
                HeldStop = GetBool(streamEvent["incomplete"]) ? streamEvent : null;
                return HeldStop == null ? [streamEvent] : [];
            default:
                return [streamEvent];
        }
    }

    static IEnumerable<JsonObject> EventsOfWholeMessage(JsonNode message)
    {
        if (message["stop_reason"] is not { } stopReason)
        {
            yield break;
        }
        var content = message["content"]!.AsArray();
        for (var index = 0; index < content.Count; index++)
        {
            yield return new()
            {
                ["type"] = "content_block_start",
                ["index"] = index,
                ["content_block"] = content[index]!.DeepClone(),
            };
            yield return new()
            {
                ["type"] = "content_block_stop",
                ["index"] = index,
                ["incomplete"] = false,
            };
        }
        yield return new()
        {
            ["type"] = "message_delta",
            ["delta"] = new JsonObject
            {
                ["stop_reason"] = stopReason.DeepClone(),
                ["stop_sequence"] = message["stop_sequence"]?.DeepClone(),
                ["stop_details"] = message["stop_details"]?.DeepClone(),
            },
            ["usage"] = message["usage"]!.DeepClone(),
        };
    }

    IEnumerable<JsonObject> Release()
    {
        var released = HeldStop;
        HeldStop = null;
        return released == null ? [] : [released];
    }

    bool StartResume(JsonObject messageDelta)
    {
        var resumption = messageDelta["delta"]!["stop_details"]?["resumption"];
        if (!turn.Resumed && GetString(resumption?["type"]) != "available")
        {
            return false;
        }
        BetaMessageContentAggregator aggregator = new();
        foreach (var json in _received)
        {
            aggregator.Add(
                JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                    json,
                    ModelBase.SerializerOptions
                )!
            );
        }
        var joined = turn.Join(ToObject(aggregator.Message()));
        if (turn.Resumed)
        {
            messageDelta["delta"]!["container"] = joined["container"]?.DeepClone();
            messageDelta["usage"] = joined["usage"]!.DeepClone();
            // A resume's message_start is hidden. Forward its metadata on the final delta,
            // using the aggregate so an explicit replacement (even []) wins.
            if (joined["input_transformations"] is { } transformations)
            {
                messageDelta["input_transformations"] ??= transformations.DeepClone();
            }
            if (joined["context_management"] is { } context)
            {
                messageDelta["context_management"] ??= context.DeepClone();
            }
        }
        return turn.StartResume(joined, requestID);
    }

    internal IEnumerable<JsonObject> Ending()
    {
        JsonObject[] ending = [.. Release(), .. _tail];
        _tail.Clear();
        return ending;
    }
}
