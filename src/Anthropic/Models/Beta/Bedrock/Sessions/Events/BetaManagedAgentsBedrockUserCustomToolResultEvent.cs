using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Event sent by the client providing the result of a custom tool execution.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserCustomToolResultEvent,
        BetaManagedAgentsBedrockUserCustomToolResultEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserCustomToolResultEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The id of the `agent.custom_tool_use` event this result corresponds to. A
    /// `session.status_idle` event's `stop_reason.event_ids` field can also list
    /// the id, but that event can come much later, or never.
    /// </summary>
    public required string CustomToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("custom_tool_use_id");
        }
        init { this._rawData.Set("custom_tool_use_id", value); }
    }

    /// <summary>
    /// The caller that sent this event. Null when no sender was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("sent_by");
        }
        init { this._rawData.Set("sent_by", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The result content returned by the tool.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockUserCustomToolResultEventContent>? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockUserCustomToolResultEventContent>
            >("content");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("content");
                return;
            }

            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockUserCustomToolResultEventContent>?>(
                "content",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether the tool execution resulted in an error.
    /// </summary>
    public bool? IsError
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_error");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("is_error");
                return;
            }

            this._rawData.Set("is_error", value);
        }
    }

    /// <summary>
    /// Timestamp when this result was processed. Omitted while the event is queued.
    /// </summary>
    public DateTimeOffset? ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("processed_at");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("processed_at");
                return;
            }

            this._rawData.Set("processed_at", value);
        }
    }

    /// <summary>
    /// Set by the server to the subagent thread this result was routed to. Omitted
    /// when it was routed to the primary thread.
    /// </summary>
    public string? SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_thread_id");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("session_thread_id");
                return;
            }

            this._rawData.Set("session_thread_id", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CustomToolUseID;
        this.SentBy?.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.custom_tool_result")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.Content ?? [])
        {
            item.Validate();
        }
        _ = this.IsError;
        _ = this.ProcessedAt;
        _ = this.SessionThreadID;
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.custom_tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserCustomToolResultEvent(
        BetaManagedAgentsBedrockUserCustomToolResultEvent betaManagedAgentsBedrockUserCustomToolResultEvent
    )
        : base(betaManagedAgentsBedrockUserCustomToolResultEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserCustomToolResultEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.custom_tool_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserCustomToolResultEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserCustomToolResultEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserCustomToolResultEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserCustomToolResultEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserCustomToolResultEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserCustomToolResultEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserCustomToolResultEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// Content block in a tool result. Can be `text`, `image`, `document`, or `search_result`.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockUserCustomToolResultEventContentConverter))]
public record class BetaManagedAgentsBedrockUserCustomToolResultEventContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsTextBlock _ =>
                    BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text,
                BetaManagedAgentsImageBlock _ =>
                    BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image,
                BetaManagedAgentsDocumentBlock _ =>
                    BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document,
                BetaManagedAgentsSearchResultBlock _ =>
                    BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Title
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsTextBlock _ => null,
                BetaManagedAgentsImageBlock _ => null,
                BetaManagedAgentsDocumentBlock x => x.Title,
                BetaManagedAgentsSearchResultBlock x => x.Title,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "title"),
            };
        }
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsTextBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsImageBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsDocumentBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsSearchResultBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockUserCustomToolResultEventContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsTextBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsTextBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsTextBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsTextBlock(
        [NotNullWhen(true)] out BetaManagedAgentsTextBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsTextBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsImageBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsImageBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsImageBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsImageBlock(
        [NotNullWhen(true)] out BetaManagedAgentsImageBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsImageBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsDocumentBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsDocumentBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsDocumentBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsDocumentBlock(
        [NotNullWhen(true)] out BetaManagedAgentsDocumentBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsDocumentBlock;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSearchResultBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsSearchResultBlock(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSearchResultBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsSearchResultBlock(
        [NotNullWhen(true)] out BetaManagedAgentsSearchResultBlock? value
    )
    {
        value = this.Value as BetaManagedAgentsSearchResultBlock;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (BetaManagedAgentsTextBlock value) =&gt; {...},
    ///     (BetaManagedAgentsImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsDocumentBlock value) =&gt; {...},
    ///     (BetaManagedAgentsSearchResultBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsTextBlock> betaManagedAgentsTextBlock,
        Action<BetaManagedAgentsImageBlock> betaManagedAgentsImageBlock,
        Action<BetaManagedAgentsDocumentBlock> betaManagedAgentsDocumentBlock,
        Action<BetaManagedAgentsSearchResultBlock> betaManagedAgentsSearchResultBlock
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsTextBlock value:
                betaManagedAgentsTextBlock(value);
                break;
            case BetaManagedAgentsImageBlock value:
                betaManagedAgentsImageBlock(value);
                break;
            case BetaManagedAgentsDocumentBlock value:
                betaManagedAgentsDocumentBlock(value);
                break;
            case BetaManagedAgentsSearchResultBlock value:
                betaManagedAgentsSearchResultBlock(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockUserCustomToolResultEventContent"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (BetaManagedAgentsTextBlock value) =&gt; {...},
    ///     (BetaManagedAgentsImageBlock value) =&gt; {...},
    ///     (BetaManagedAgentsDocumentBlock value) =&gt; {...},
    ///     (BetaManagedAgentsSearchResultBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsTextBlock, T> betaManagedAgentsTextBlock,
        Func<BetaManagedAgentsImageBlock, T> betaManagedAgentsImageBlock,
        Func<BetaManagedAgentsDocumentBlock, T> betaManagedAgentsDocumentBlock,
        Func<BetaManagedAgentsSearchResultBlock, T> betaManagedAgentsSearchResultBlock
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsTextBlock value => betaManagedAgentsTextBlock(value),
            BetaManagedAgentsImageBlock value => betaManagedAgentsImageBlock(value),
            BetaManagedAgentsDocumentBlock value => betaManagedAgentsDocumentBlock(value),
            BetaManagedAgentsSearchResultBlock value => betaManagedAgentsSearchResultBlock(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockUserCustomToolResultEventContent"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsTextBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsImageBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsDocumentBlock value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockUserCustomToolResultEventContent(
        BetaManagedAgentsSearchResultBlock value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockUserCustomToolResultEventContent"
            );
        }
        this.Switch(
            (betaManagedAgentsTextBlock) => betaManagedAgentsTextBlock.Validate(),
            (betaManagedAgentsImageBlock) => betaManagedAgentsImageBlock.Validate(),
            (betaManagedAgentsDocumentBlock) => betaManagedAgentsDocumentBlock.Validate(),
            (betaManagedAgentsSearchResultBlock) => betaManagedAgentsSearchResultBlock.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockUserCustomToolResultEventContent? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaManagedAgentsTextBlock _ => 0,
            BetaManagedAgentsImageBlock _ => 1,
            BetaManagedAgentsDocumentBlock _ => 2,
            BetaManagedAgentsSearchResultBlock _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockUserCustomToolResultEventContentConverter
    : JsonConverter<BetaManagedAgentsBedrockUserCustomToolResultEventContent>
{
    public override BetaManagedAgentsBedrockUserCustomToolResultEventContent? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsTextBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "image":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsImageBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "document":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsDocumentBlock>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "search_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSearchResultBlock>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new BetaManagedAgentsBedrockUserCustomToolResultEventContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockUserCustomToolResultEventContentTypeConverter))]
public enum BetaManagedAgentsBedrockUserCustomToolResultEventContentType
{
    Text = 252610450,
    Image = 1476211389,
    Document = 844515120,
    SearchResult = 44596033,
}

sealed class BetaManagedAgentsBedrockUserCustomToolResultEventContentTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
{
    public override BetaManagedAgentsBedrockUserCustomToolResultEventContentType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text,
            "image" => BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image,
            "document" => BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document,
            "search_result" =>
                BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult,
            _ => (BetaManagedAgentsBedrockUserCustomToolResultEventContentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text => "text",
                BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image => "image",
                BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document => "document",
                BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult =>
                    "search_result",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
