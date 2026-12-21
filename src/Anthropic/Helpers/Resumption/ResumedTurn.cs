using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic.Core;
using Anthropic.Helpers.Fallbacks;
using Anthropic.Models.Beta.Messages;
using static Anthropic.Core.JsonNodes;

namespace Anthropic.Helpers.Resumption;

internal sealed class ResumedTurn(
    MessageCreateParams request,
    int? maxResumes,
    Func<BetaAutoResumeContext, bool>? shouldResume
)
{
    readonly Dictionary<ApiEnum<string, BetaStopReason>, int> _resumesTaken = [];
    readonly Dictionary<string, JsonObject> _usageByModel = [];
    readonly JsonArray _iterations = [];
    readonly JsonArray _content = [];
    JsonNode? _container;
    string? _token;

    internal BetaMessage? LastStop { get; private set; }

    internal string? LastMessageID { get; private set; }

    internal int ContentCount => _content.Count;

    internal bool Resumed => _resumesTaken.Values.Sum() > 0;

    internal JsonObject Join(JsonObject message)
    {
        foreach (var block in message["content"]!.AsArray())
        {
            _content.Add(block!.DeepClone());
        }
        _container = message["container"] ?? _container;
        LastMessageID = GetString(message["id"]);

        var usage = message["usage"]!.AsObject();
        var model = GetString(message["model"])!;
        JsonArray iterations = usage["iterations"] is JsonArray { Count: > 0 } own
            ? own
            : [WireShape.MessageIteration(model, usage)];
        var start = _iterations.Count;
        var servingModel = model;
        foreach (var iteration in iterations.Reverse())
        {
            var entry = iteration!.DeepClone();
            if (GetString(entry["type"]) is "message" or "fallback_message")
            {
                servingModel = GetString(entry["model"]) ?? servingModel;
                entry["model"] = servingModel;
            }
            _iterations.Insert(start, entry);
        }
        if (!_usageByModel.TryGetValue(model, out var total))
        {
            _usageByModel[model] = total = [];
        }
        AddCounts(total, usage);

        var joined = message.DeepClone().AsObject();
        joined["content"] = _content.DeepClone();
        joined["container"] = _container?.DeepClone();
        joined["usage"] = total.DeepClone();
        joined["usage"]!["iterations"] = _iterations.DeepClone();
        return joined;
    }

    static void AddCounts(JsonObject total, JsonObject usage)
    {
        foreach (var field in usage)
        {
            if (field.Value is JsonObject counts)
            {
                if (total[field.Key] is not JsonObject nested)
                {
                    total[field.Key] = nested = [];
                }
                AddCounts(nested, counts);
            }
            else if (GetLong(field.Value) is { } count)
            {
                total[field.Key] = count + (GetLong(total[field.Key]) ?? 0);
            }
            else if (field.Value != null || !total.ContainsKey(field.Key))
            {
                total[field.Key] = field.Value?.DeepClone();
            }
        }
    }

    internal bool StartResume(JsonObject joined, string? requestID)
    {
        var resumption = joined["stop_details"]?["resumption"];
        if (
            GetString(resumption?["type"]) != "available"
            || _resumesTaken.Values.Sum() >= maxResumes
        )
        {
            return false;
        }

        _token = GetString(resumption!["token"]);
        LastStop = joined.Deserialize<BetaMessage>(ModelBase.SerializerOptions)!;
        var stopReason = LastStop.StopReason!;
        _resumesTaken.TryGetValue(stopReason, out var resumesTaken);
        _resumesTaken[stopReason] = resumesTaken;
        if (
            shouldResume?.Invoke(
                new()
                {
                    Message = LastStop,
                    Request = request,
                    RequestId = requestID,
                    ResumesTaken = new ReadOnlyDictionary<ApiEnum<string, BetaStopReason>, int>(
                        _resumesTaken.ToDictionary(taken => taken.Key, taken => taken.Value)
                    ),
                }
            ) == false
        )
        {
            return false;
        }

        _resumesTaken[stopReason]++;
        return true;
    }

    internal JsonObject NextBody(JsonObject firstBody)
    {
        var body = firstBody.DeepClone().AsObject();
        body["resumption"] = new JsonObject { ["type"] = "enabled", ["token"] = _token };
        if (_content.Count > 0)
        {
            var messages = body["messages"]!.AsArray();
            if (GetString(messages.LastOrDefault()?["role"]) != "assistant")
            {
                messages.Add(
                    new JsonObject { ["role"] = "assistant", ["content"] = new JsonArray() }
                );
            }
            var last = messages.Last()!;
            last["content"] = new JsonArray(
                [.. ToBlocks(last["content"]).Concat(_content).Select(block => block!.DeepClone())]
            );
        }
        if (_container != null)
        {
            var id = _container["id"]!.DeepClone();
            if (body["container"] is JsonObject container)
            {
                container["id"] = id;
            }
            else
            {
                body["container"] = id;
            }
        }
        return body;
    }

    static JsonArray ToBlocks(JsonNode? content) =>
        GetString(content) switch
        {
            null => content!.AsArray(),
            "" => [],
            var text => [new JsonObject { ["type"] = "text", ["text"] = text }],
        };
}
