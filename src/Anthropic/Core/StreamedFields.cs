using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Anthropic.Core.JsonNodes;

namespace Anthropic.Core;

internal static class StreamedFields
{
    internal static Dictionary<string, JsonElement> MergeUsage(JsonModel usage, JsonModel delta)
    {
        var merged = usage.RawData.ToDictionary(field => field.Key, field => field.Value);
        foreach (var field in delta.RawData)
        {
            if (field.Value.ValueKind != JsonValueKind.Null)
            {
                merged[field.Key] = field.Value;
            }
        }
        return merged;
    }

    internal static JsonObject MergeBlock(JsonElement start, IEnumerable<JsonElement> deltas)
    {
        var block = JsonObject.Create(start)!;
        Dictionary<string, StringBuilder> texts = [];
        StringBuilder partialJson = new();
        foreach (var delta in deltas.Select(json => JsonObject.Create(json)!))
        {
            switch (GetString(delta["type"]))
            {
                case "text_delta":
                    Append("text", delta);
                    break;
                case "thinking_delta":
                    Append("thinking", delta);
                    break;
                case "signature_delta":
                    block["signature"] = GetString(delta["signature"]);
                    break;
                case "input_json_delta":
                    partialJson.Append(GetString(delta["partial_json"]));
                    break;
                case "citations_delta":
                    var citations = block["citations"] ??= new JsonArray();
                    (citations as JsonArray)?.Add(delta["citation"]?.DeepClone());
                    break;
                case "compaction_delta":
                    block["content"] = GetString(delta["content"]);
                    if (delta.ContainsKey("encrypted_content"))
                    {
                        block["encrypted_content"] = GetString(delta["encrypted_content"]);
                    }
                    break;
            }
        }
        foreach (var text in texts)
        {
            block[text.Key] = text.Value.ToString();
        }
        if (block.ContainsKey("input") && ParseObject(partialJson.ToString()) is { } input)
        {
            block["input"] = input;
        }
        return block;

        void Append(string field, JsonObject delta)
        {
            if (!texts.TryGetValue(field, out var text))
            {
                texts[field] = text = new(GetString(block[field] ??= ""));
            }
            text.Append(GetString(delta[field]));
        }
    }
}
