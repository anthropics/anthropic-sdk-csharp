using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace Anthropic.Core;

/// <summary>
/// A <see cref="JsonElement"/> that can contain <see cref="BinaryContent"/>.
///
/// <para>Use <see cref="MultipartJsonSerializer"/> to construct or read instances of this class.</para>
/// </summary>
public readonly struct MultipartJsonElement
{
    /// <summary>
    /// A <see cref="JsonElement"/> with <see cref="BinaryContents">placeholders</see>
    /// for <see cref="BinaryContent"/>.
    /// </summary>
    internal JsonElement Json { get; init; } = default;

    /// <summary>
    /// A dictionary from placeholder string in <see cref="Json">the JSON</see> to
    /// <see cref="BinaryContent"/>.
    /// </summary>
    internal IReadOnlyDictionary<Guid, BinaryContent> BinaryContents { get; init; } =
        FrozenDictionary.ToFrozenDictionary(new Dictionary<Guid, BinaryContent>());

    public static implicit operator MultipartJsonElement(JsonElement json) => new() { Json = json };

    public MultipartJsonElement() { }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this),
            ModelBase.ToStringSerializerOptions
        );

    public static bool DeepEquals(MultipartJsonElement a, MultipartJsonElement b) =>
        MultipartJsonElement.DeepEqualsInner(a.Json, a.BinaryContents, b.Json, b.BinaryContents);

    static bool DeepEqualsInner(
        JsonElement jsonA,
        IReadOnlyDictionary<Guid, BinaryContent> binaryA,
        JsonElement jsonB,
        IReadOnlyDictionary<Guid, BinaryContent> binaryB
    )
    {
        if (jsonA.ValueKind != jsonB.ValueKind)
        {
            return false;
        }

        switch (jsonA.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
            case JsonValueKind.True:
            case JsonValueKind.False:
                return true;
            case JsonValueKind.Number:
                return JsonElement.DeepEquals(jsonA, jsonB);
            case JsonValueKind.String:
                BinaryContent? aContent = null;

                BinaryContent? bContent = null;

                if (jsonA.TryGetGuid(out var guidA) && binaryA.TryGetValue(guidA, out var a))
                {
                    aContent = a;
                }

                if (jsonB.TryGetGuid(out var guidB) && binaryB.TryGetValue(guidB, out var b))
                {
                    bContent = b;
                }

                if (aContent != null && bContent != null)
                {
                    return aContent == bContent;
                }
                else if (aContent == null && bContent == null)
                {
                    return jsonA.GetString() == jsonB.GetString();
                }
                else
                {
                    return false;
                }
            case JsonValueKind.Object:
                Dictionary<string, JsonElement> propertiesA = [];

                foreach (var item1 in jsonA.EnumerateObject())
                {
                    propertiesA[item1.Name] = item1.Value;
                }

                Dictionary<string, JsonElement> propertiesB = [];

                foreach (var item1 in jsonB.EnumerateObject())
                {
                    propertiesB[item1.Name] = item1.Value;
                }

                if (propertiesA.Count != propertiesB.Count)
                {
                    return false;
                }

                foreach (var property in propertiesA)
                {
                    if (!propertiesB.TryGetValue(property.Key, out var b1))
                    {
                        return false;
                    }

                    if (!MultipartJsonElement.DeepEqualsInner(property.Value, binaryA, b1, binaryB))
                    {
                        return false;
                    }
                }

                return true;
            case JsonValueKind.Array:
                if (jsonA.GetArrayLength() != jsonB.GetArrayLength())
                {
                    return false;
                }

                var i = 0;
                foreach (var item in jsonA.EnumerateArray())
                {
                    if (!MultipartJsonElement.DeepEqualsInner(item, binaryA, jsonB[i], binaryB))
                    {
                        return false;
                    }

                    i++;
                }

                return true;
            default:
                throw new InvalidOperationException("Unreachable");
        }
    }
}

/// <summary>
/// A serializer for mixed JSON and binary content.
/// </summary>
public static class MultipartJsonSerializer
{
    /// <summary>
    /// The current dictionary from placeholder string to <see cref="BinaryContent"/> to use for
    /// serialization/deserialization.
    ///
    /// <para>This isn't a local variable because we want to share <see cref="JsonSerializerOptions"/>
    /// for performance. It's also a thread local to avoid data races between threads.</para>
    /// </summary>
    static readonly ThreadLocal<Dictionary<Guid, BinaryContent>?> CurrentBinaryContents = new(() =>
        null
    );

    internal static Dictionary<Guid, BinaryContent> BinaryContents
    {
        get
        {
            return CurrentBinaryContents.Value
                ?? throw new InvalidOperationException(
                    "Cannot convert BinaryContent without MultipartJsonSerializer"
                );
        }
    }

#pragma warning disable IDE0028 // The collection expression it asks for does not compile on netstandard2.0.
    static readonly ThreadLocal<
        ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions>
    > MultipartSerializerOptionsCache = new(() => new());
#pragma warning restore IDE0028

    static readonly JsonSerializerOptions DefaultMultipartSerializerOptions =
        MultipartSerializerOptions(new());

    static JsonSerializerOptions MultipartSerializerOptions(JsonSerializerOptions? options = null)
    {
        if (options == null)
        {
            return DefaultMultipartSerializerOptions;
        }

        if (!MultipartSerializerOptionsCache.Value!.TryGetValue(options, out var multipartOptions))
        {
            multipartOptions = new(options);
            multipartOptions.Converters.Add(new BinaryContentConverter());
            multipartOptions.Converters.Add(new MultipartJsonElementConverter());
            MultipartSerializerOptionsCache.Value!.Add(options, multipartOptions);
        }

        return multipartOptions;
    }

    public static MultipartJsonElement SerializeToElement<T>(
        T value,
        JsonSerializerOptions? options = null
    )
    {
        var previousBinaryContents = CurrentBinaryContents.Value;
        try
        {
            CurrentBinaryContents.Value = [];
            var element = JsonSerializer.SerializeToElement(
                value,
                MultipartSerializerOptions(options)
            );
            return new()
            {
                Json = element,
                BinaryContents = FrozenDictionary.ToFrozenDictionary(CurrentBinaryContents.Value!),
            };
        }
        finally
        {
            CurrentBinaryContents.Value = previousBinaryContents;
        }
    }

    public static T? Deserialize<T>(
        MultipartJsonElement element,
        JsonSerializerOptions? options = null
    )
    {
        var previousBinaryContents = CurrentBinaryContents.Value;
        try
        {
            CurrentBinaryContents.Value = Enumerable.ToDictionary(
                element.BinaryContents,
                (e) => e.Key,
                (e) => e.Value
            );
            return JsonSerializer.Deserialize<T>(element.Json, MultipartSerializerOptions(options));
        }
        finally
        {
            CurrentBinaryContents.Value = previousBinaryContents;
        }
    }

    public static MultipartFormDataContent Serialize<T>(
        T value,
        JsonSerializerOptions? options = null
    )
    {
        var formDataContent = new MultipartFormDataContent();

#if NET
        // Add(content, name, fileName) writes a non-ASCII file name as an RFC 2047 encoded-word plus
        // `filename*`, which form-data servers don't read (RFC 7578 §4.2), so it goes out as raw UTF-8.
        formDataContent.HeaderEncodingSelector = (_, _) => Encoding.UTF8;
        void AddFile(HttpContent part, string partName, string partFileName)
        {
            formDataContent.Add(part, partName);
            var disposition = part.Headers.ContentDisposition;
            var escapedFileName = partFileName
                .Replace("\r", "%0D")
                .Replace("\n", "%0A")
                .Replace("\"", "%22");
            part.Headers.Remove("Content-Disposition");
            part.Headers.TryAddWithoutValidation(
                "Content-Disposition",
                $"{disposition}; filename=\"{escapedFileName}\""
            );
        }
#endif

        var multipartElement = MultipartJsonSerializer.SerializeToElement(value, options);
        void SerializeParts(string name, JsonElement element)
        {
            HttpContent? content;
            string? fileName = null;
            switch (element.ValueKind)
            {
                case JsonValueKind.Undefined:
                case JsonValueKind.Null:
                    return;
                case JsonValueKind.Number:
                    content = new StringContent(element.ToString());
                    break;
                case JsonValueKind.String:
                    if (
                        element.TryGetGuid(out var guid)
                        && multipartElement.BinaryContents.TryGetValue(guid, out var binaryContent)
                    )
                    {
                        content = binaryContent.ToHttpContent();
                        content.Headers.ContentType = binaryContent.ContentType;
                        fileName = binaryContent.FileName;
                    }
                    else
                    {
                        content = new StringContent(element.ToString());
                    }
                    break;
                case JsonValueKind.True:
                    content = new StringContent("true");
                    break;
                case JsonValueKind.False:
                    content = new StringContent("false");
                    break;
                case JsonValueKind.Object:
                    foreach (var item in element.EnumerateObject())
                    {
                        SerializeParts(
                            name == "" ? item.Name : string.Format("{0}[{1}]", name, item.Name),
                            item.Value
                        );
                    }
                    return;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                    {
                        SerializeParts(string.Format("{0}[]", name), item);
                    }
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(element));
            }

            if (content != null)
            {
                if (name == "")
                {
                    formDataContent.Add(content);
                }
                else if (string.IsNullOrEmpty(fileName))
                {
                    formDataContent.Add(content, name);
                }
                else
                {
#if NET
                    AddFile(content, name, fileName);
#else
                    formDataContent.Add(content, name, fileName);
#endif
                }
            }
        }
        SerializeParts("", multipartElement.Json);
        return formDataContent;
    }

    /// <summary>
    /// Whether every binary part of the given body can be sent again on a retry; false when any part reads from
    /// a caller's stream (see <see cref="BinaryContent.IsRepeatable"/>).
    /// </summary>
    internal static bool IsRepeatable(IReadOnlyDictionary<string, MultipartJsonElement> body) =>
        Enumerable.All(
            body.Values,
            (element) =>
                Enumerable.All(element.BinaryContents.Values, (content) => content.IsRepeatable)
        );
}

/// <summary>
/// A JSON converter that serializes/deserializes mixed JSON and binary content.
///
/// <para>It uses placeholder IDs (see <see cref="BinaryContentConverter"/>), which are written/read
/// to/from a thread-local dictionary, so it's expected that this converter is only invoked via
/// <see cref="MultipartJsonSerializer"/>, which ensures the dictionary is set up correctly.</para>
/// </summary>
sealed class MultipartJsonElementConverter : JsonConverter<MultipartJsonElement>
{
    public override MultipartJsonElement Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Json = JsonSerializer.Deserialize<JsonElement>(ref reader, options),
            BinaryContents = MultipartJsonSerializer.BinaryContents,
        };

    public override void Write(
        Utf8JsonWriter writer,
        MultipartJsonElement value,
        JsonSerializerOptions options
    )
    {
        foreach (var item in value.BinaryContents)
        {
            MultipartJsonSerializer.BinaryContents.Add(item.Key, item.Value);
        }
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// A JSON converter that serializes/deserializes binary content to/from placeholder IDs.
///
/// <para>The placeholder IDs are written/read to/from a thread-local dictionary, so it's expected that
/// this converter is only invoked via <see cref="MultipartJsonSerializer"/>, which ensures the
/// dictionary is set up correctly.</para>
/// </summary>
sealed class BinaryContentConverter : JsonConverter<BinaryContent>
{
    public override BinaryContent Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        MultipartJsonSerializer.BinaryContents[
            JsonSerializer.Deserialize<Guid>(ref reader, options)
        ];

    public override void Write(
        Utf8JsonWriter writer,
        BinaryContent value,
        JsonSerializerOptions options
    )
    {
        var guid = Guid.NewGuid();
        MultipartJsonSerializer.BinaryContents[guid] = value;
        JsonSerializer.Serialize(writer, guid, options);
    }
}
