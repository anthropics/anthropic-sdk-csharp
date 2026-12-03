using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(RawMessageStreamEventConverter))]
public record class RawMessageStreamEvent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, RawMessageStreamEventType> Type
    {
        get
        {
            return this.Value switch
            {
                RawMessageStartEvent _ => RawMessageStreamEventType.MessageStart,
                RawMessageDeltaEvent _ => RawMessageStreamEventType.MessageDelta,
                RawMessageStopEvent _ => RawMessageStreamEventType.MessageStop,
                RawContentBlockStartEvent _ => RawMessageStreamEventType.ContentBlockStart,
                RawContentBlockDeltaEvent _ => RawMessageStreamEventType.ContentBlockDelta,
                RawContentBlockStopEvent _ => RawMessageStreamEventType.ContentBlockStop,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, RawMessageStreamEventType>
                >(this.Json, "type"),
            };
        }
    }

    public long? Index
    {
        get
        {
            return this.Value switch
            {
                RawMessageStartEvent _ => null,
                RawMessageDeltaEvent _ => null,
                RawMessageStopEvent _ => null,
                RawContentBlockStartEvent x => x.Index,
                RawContentBlockDeltaEvent x => x.Index,
                RawContentBlockStopEvent x => x.Index,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(this.Json, "index"),
            };
        }
    }

    public RawMessageStreamEvent(RawMessageStartEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(RawMessageDeltaEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(RawMessageStopEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(RawContentBlockStartEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(RawContentBlockDeltaEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(RawContentBlockStopEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public RawMessageStreamEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawMessageStartEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStart(out var value)) {
    ///     // `value` is of type `RawMessageStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStart([NotNullWhen(true)] out RawMessageStartEvent? value)
    {
        value = this.Value as RawMessageStartEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawMessageDeltaEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDelta(out var value)) {
    ///     // `value` is of type `RawMessageDeltaEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDelta([NotNullWhen(true)] out RawMessageDeltaEvent? value)
    {
        value = this.Value as RawMessageDeltaEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawMessageStopEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStop(out var value)) {
    ///     // `value` is of type `RawMessageStopEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStop([NotNullWhen(true)] out RawMessageStopEvent? value)
    {
        value = this.Value as RawMessageStopEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawContentBlockStartEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContentBlockStart(out var value)) {
    ///     // `value` is of type `RawContentBlockStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContentBlockStart([NotNullWhen(true)] out RawContentBlockStartEvent? value)
    {
        value = this.Value as RawContentBlockStartEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawContentBlockDeltaEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContentBlockDelta(out var value)) {
    ///     // `value` is of type `RawContentBlockDeltaEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContentBlockDelta([NotNullWhen(true)] out RawContentBlockDeltaEvent? value)
    {
        value = this.Value as RawContentBlockDeltaEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RawContentBlockStopEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContentBlockStop(out var value)) {
    ///     // `value` is of type `RawContentBlockStopEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContentBlockStop([NotNullWhen(true)] out RawContentBlockStopEvent? value)
    {
        value = this.Value as RawContentBlockStopEvent;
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
    ///     (RawMessageStartEvent value) =&gt; {...},
    ///     (RawMessageDeltaEvent value) =&gt; {...},
    ///     (RawMessageStopEvent value) =&gt; {...},
    ///     (RawContentBlockStartEvent value) =&gt; {...},
    ///     (RawContentBlockDeltaEvent value) =&gt; {...},
    ///     (RawContentBlockStopEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<RawMessageStartEvent> start,
        System::Action<RawMessageDeltaEvent> delta,
        System::Action<RawMessageStopEvent> stop,
        System::Action<RawContentBlockStartEvent> contentBlockStart,
        System::Action<RawContentBlockDeltaEvent> contentBlockDelta,
        System::Action<RawContentBlockStopEvent> contentBlockStop
    )
    {
        switch (this.Value)
        {
            case RawMessageStartEvent value:
                start(value);
                break;
            case RawMessageDeltaEvent value:
                delta(value);
                break;
            case RawMessageStopEvent value:
                stop(value);
                break;
            case RawContentBlockStartEvent value:
                contentBlockStart(value);
                break;
            case RawContentBlockDeltaEvent value:
                contentBlockDelta(value);
                break;
            case RawContentBlockStopEvent value:
                contentBlockStop(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of RawMessageStreamEvent"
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
    ///     (RawMessageStartEvent value) =&gt; {...},
    ///     (RawMessageDeltaEvent value) =&gt; {...},
    ///     (RawMessageStopEvent value) =&gt; {...},
    ///     (RawContentBlockStartEvent value) =&gt; {...},
    ///     (RawContentBlockDeltaEvent value) =&gt; {...},
    ///     (RawContentBlockStopEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<RawMessageStartEvent, T> start,
        System::Func<RawMessageDeltaEvent, T> delta,
        System::Func<RawMessageStopEvent, T> stop,
        System::Func<RawContentBlockStartEvent, T> contentBlockStart,
        System::Func<RawContentBlockDeltaEvent, T> contentBlockDelta,
        System::Func<RawContentBlockStopEvent, T> contentBlockStop
    )
    {
        return this.Value switch
        {
            RawMessageStartEvent value => start(value),
            RawMessageDeltaEvent value => delta(value),
            RawMessageStopEvent value => stop(value),
            RawContentBlockStartEvent value => contentBlockStart(value),
            RawContentBlockDeltaEvent value => contentBlockDelta(value),
            RawContentBlockStopEvent value => contentBlockStop(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of RawMessageStreamEvent"
            ),
        };
    }

    public static implicit operator RawMessageStreamEvent(RawMessageStartEvent value) => new(value);

    public static implicit operator RawMessageStreamEvent(RawMessageDeltaEvent value) => new(value);

    public static implicit operator RawMessageStreamEvent(RawMessageStopEvent value) => new(value);

    public static implicit operator RawMessageStreamEvent(RawContentBlockStartEvent value) =>
        new(value);

    public static implicit operator RawMessageStreamEvent(RawContentBlockDeltaEvent value) =>
        new(value);

    public static implicit operator RawMessageStreamEvent(RawContentBlockStopEvent value) =>
        new(value);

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
                "Data did not match any variant of RawMessageStreamEvent"
            );
        }
        this.Switch(
            (start) => start.Validate(),
            (delta) => delta.Validate(),
            (stop) => stop.Validate(),
            (contentBlockStart) => contentBlockStart.Validate(),
            (contentBlockDelta) => contentBlockDelta.Validate(),
            (contentBlockStop) => contentBlockStop.Validate()
        );
    }

    public virtual bool Equals(RawMessageStreamEvent? other) =>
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
            RawMessageStartEvent _ => 0,
            RawMessageDeltaEvent _ => 1,
            RawMessageStopEvent _ => 2,
            RawContentBlockStartEvent _ => 3,
            RawContentBlockDeltaEvent _ => 4,
            RawContentBlockStopEvent _ => 5,
            _ => -1,
        };
    }
}

sealed class RawMessageStreamEventConverter : JsonConverter<RawMessageStreamEvent>
{
    public override RawMessageStreamEvent? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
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
            case "message_start":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawMessageStartEvent>(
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
            case "message_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawMessageDeltaEvent>(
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
            case "message_stop":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawMessageStopEvent>(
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
            case "content_block_start":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawContentBlockStartEvent>(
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
            case "content_block_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawContentBlockDeltaEvent>(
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
            case "content_block_stop":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RawContentBlockStopEvent>(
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
                return new RawMessageStreamEvent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        RawMessageStreamEvent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(RawMessageStreamEventTypeConverter))]
public enum RawMessageStreamEventType
{
    MessageStart = 0,
    MessageDelta = 1,
    MessageStop = 2,
    ContentBlockStart = 3,
    ContentBlockDelta = 4,
    ContentBlockStop = 5,
}

sealed class RawMessageStreamEventTypeConverter : JsonConverter<RawMessageStreamEventType>
{
    public override RawMessageStreamEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "message_start" => RawMessageStreamEventType.MessageStart,
            "message_delta" => RawMessageStreamEventType.MessageDelta,
            "message_stop" => RawMessageStreamEventType.MessageStop,
            "content_block_start" => RawMessageStreamEventType.ContentBlockStart,
            "content_block_delta" => RawMessageStreamEventType.ContentBlockDelta,
            "content_block_stop" => RawMessageStreamEventType.ContentBlockStop,
            _ => (RawMessageStreamEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        RawMessageStreamEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                RawMessageStreamEventType.MessageStart => "message_start",
                RawMessageStreamEventType.MessageDelta => "message_delta",
                RawMessageStreamEventType.MessageStop => "message_stop",
                RawMessageStreamEventType.ContentBlockStart => "content_block_start",
                RawMessageStreamEventType.ContentBlockDelta => "content_block_delta",
                RawMessageStreamEventType.ContentBlockStop => "content_block_stop",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
