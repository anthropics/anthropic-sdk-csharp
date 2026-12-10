using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Anthropic.Core;

static class FriendlyJsonPrinter
{
    public static JsonElement PrintValue(JsonElement value) => value;

    public static JsonElement PrintValue(IReadOnlyDictionary<string, JsonElement> value) =>
        JsonSerializer.SerializeToElement(value);

    public static JsonElement PrintValue(IReadOnlyList<JsonElement> value) =>
        JsonSerializer.SerializeToElement(value);

    /// <summary>
    /// Hides the values of the properties with the given keys. The key &lt;c&gt;token&lt;/c&gt;
    /// is for a property at the top of the JSON, and &lt;c&gt;auth.token&lt;/c&gt;
    /// is for one in the value of any &lt;c&gt;auth&lt;/c&gt; property.
    /// </summary>
    public static string Redact(string json, params string[] keys)
    {
        return JsonSerializer.Serialize(
            Redact(JsonSerializer.Deserialize<JsonElement>(json), ""),
            ModelBase.ToStringSerializerOptions
        );

        JsonElement Redact(JsonElement value, string parent)
        {
            if (value.ValueKind == JsonValueKind.Array)
            {
                return JsonSerializer.SerializeToElement(
                    Enumerable.Select(value.EnumerateArray(), (item) => Redact(item, parent))
                );
            }
            if (value.ValueKind != JsonValueKind.Object)
            {
                return value;
            }

            var ret = new Dictionary<string, JsonElement>();
            foreach (var property in value.EnumerateObject())
            {
                ret[property.Name] = Enumerable.Contains(keys, parent + property.Name)
                    ? JsonSerializer.SerializeToElement("REDACTED")
                    : Redact(property.Value, property.Name + ".");
            }
            return PrintValue(ret);
        }
    }

    public static JsonElement PrintValue(IReadOnlyDictionary<string, MultipartJsonElement> value)
    {
        int binaryContentCount = 0;
        var ret = new Dictionary<string, JsonElement>();
        foreach (var item in value)
        {
            ret[item.Key] = PrintValue(
                item.Value.Json,
                item.Value.BinaryContents,
                ref binaryContentCount
            );
        }
        return PrintValue(ret);
    }

    public static JsonElement PrintValue(MultipartJsonElement value)
    {
        int binaryContentCount = 0;
        return PrintValue(value.Json, value.BinaryContents, ref binaryContentCount);
    }

    static JsonElement PrintValue(
        JsonElement json,
        IReadOnlyDictionary<Guid, BinaryContent> binaryContent,
        ref int binaryContentCount
    )
    {
        switch (json.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
            case JsonValueKind.Number:
            case JsonValueKind.True:
            case JsonValueKind.False:
                return json;
            case JsonValueKind.String:
                return json.TryGetGuid(out var guid) && binaryContent.ContainsKey(guid)
                    ? JsonSerializer.SerializeToElement($"[Binary Content {binaryContentCount++}]")
                    : json;
            case JsonValueKind.Object:
            {
                var ret = new Dictionary<string, JsonElement>();
                foreach (var item in json.EnumerateObject())
                {
                    ret[item.Name] = PrintValue(item.Value, binaryContent, ref binaryContentCount);
                }
                return PrintValue(ret);
            }
            case JsonValueKind.Array:
            {
                var ret = new List<JsonElement>();
                foreach (var item in json.EnumerateArray())
                {
                    ret.Add(PrintValue(item, binaryContent, ref binaryContentCount));
                }
                return PrintValue(ret);
            }
            default:
                throw new InvalidOperationException("Unreachable");
        }
    }
}
