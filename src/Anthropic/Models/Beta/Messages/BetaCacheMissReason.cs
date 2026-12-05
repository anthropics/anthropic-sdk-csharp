using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaCacheMissReasonConverter))]
public record class BetaCacheMissReason : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public long? CacheMissedInputTokens
    {
        get
        {
            return this.Value switch
            {
                BetaCacheMissModelChanged x => x.CacheMissedInputTokens,
                BetaCacheMissSystemChanged x => x.CacheMissedInputTokens,
                BetaCacheMissToolsChanged x => x.CacheMissedInputTokens,
                BetaCacheMissMessagesChanged x => x.CacheMissedInputTokens,
                BetaCacheMissPreviousMessageNotFound _ => null,
                BetaCacheMissUnavailable _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "cache_missed_input_tokens"
                ),
            };
        }
    }

    public ApiEnum<string, BetaCacheMissReasonType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaCacheMissModelChanged _ => BetaCacheMissReasonType.ModelChanged,
                BetaCacheMissSystemChanged _ => BetaCacheMissReasonType.SystemChanged,
                BetaCacheMissToolsChanged _ => BetaCacheMissReasonType.ToolsChanged,
                BetaCacheMissMessagesChanged _ => BetaCacheMissReasonType.MessagesChanged,
                BetaCacheMissPreviousMessageNotFound _ =>
                    BetaCacheMissReasonType.PreviousMessageNotFound,
                BetaCacheMissUnavailable _ => BetaCacheMissReasonType.Unavailable,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaCacheMissReasonType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaCacheMissReason(BetaCacheMissModelChanged value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(BetaCacheMissSystemChanged value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(BetaCacheMissToolsChanged value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(BetaCacheMissMessagesChanged value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(
        BetaCacheMissPreviousMessageNotFound value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(BetaCacheMissUnavailable value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCacheMissReason(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissModelChanged"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickModelChanged(out var value)) {
    ///     // `value` is of type `BetaCacheMissModelChanged`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickModelChanged([NotNullWhen(true)] out BetaCacheMissModelChanged? value)
    {
        value = this.Value as BetaCacheMissModelChanged;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissSystemChanged"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSystemChanged(out var value)) {
    ///     // `value` is of type `BetaCacheMissSystemChanged`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSystemChanged([NotNullWhen(true)] out BetaCacheMissSystemChanged? value)
    {
        value = this.Value as BetaCacheMissSystemChanged;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissToolsChanged"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolsChanged(out var value)) {
    ///     // `value` is of type `BetaCacheMissToolsChanged`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolsChanged([NotNullWhen(true)] out BetaCacheMissToolsChanged? value)
    {
        value = this.Value as BetaCacheMissToolsChanged;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissMessagesChanged"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMessagesChanged(out var value)) {
    ///     // `value` is of type `BetaCacheMissMessagesChanged`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMessagesChanged([NotNullWhen(true)] out BetaCacheMissMessagesChanged? value)
    {
        value = this.Value as BetaCacheMissMessagesChanged;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissPreviousMessageNotFound"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPreviousMessageNotFound(out var value)) {
    ///     // `value` is of type `BetaCacheMissPreviousMessageNotFound`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPreviousMessageNotFound(
        [NotNullWhen(true)] out BetaCacheMissPreviousMessageNotFound? value
    )
    {
        value = this.Value as BetaCacheMissPreviousMessageNotFound;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCacheMissUnavailable"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUnavailable(out var value)) {
    ///     // `value` is of type `BetaCacheMissUnavailable`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUnavailable([NotNullWhen(true)] out BetaCacheMissUnavailable? value)
    {
        value = this.Value as BetaCacheMissUnavailable;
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
    ///     (BetaCacheMissModelChanged value) =&gt; {...},
    ///     (BetaCacheMissSystemChanged value) =&gt; {...},
    ///     (BetaCacheMissToolsChanged value) =&gt; {...},
    ///     (BetaCacheMissMessagesChanged value) =&gt; {...},
    ///     (BetaCacheMissPreviousMessageNotFound value) =&gt; {...},
    ///     (BetaCacheMissUnavailable value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaCacheMissModelChanged> modelChanged,
        System::Action<BetaCacheMissSystemChanged> systemChanged,
        System::Action<BetaCacheMissToolsChanged> toolsChanged,
        System::Action<BetaCacheMissMessagesChanged> messagesChanged,
        System::Action<BetaCacheMissPreviousMessageNotFound> previousMessageNotFound,
        System::Action<BetaCacheMissUnavailable> unavailable
    )
    {
        switch (this.Value)
        {
            case BetaCacheMissModelChanged value:
                modelChanged(value);
                break;
            case BetaCacheMissSystemChanged value:
                systemChanged(value);
                break;
            case BetaCacheMissToolsChanged value:
                toolsChanged(value);
                break;
            case BetaCacheMissMessagesChanged value:
                messagesChanged(value);
                break;
            case BetaCacheMissPreviousMessageNotFound value:
                previousMessageNotFound(value);
                break;
            case BetaCacheMissUnavailable value:
                unavailable(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaCacheMissReason"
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
    ///     (BetaCacheMissModelChanged value) =&gt; {...},
    ///     (BetaCacheMissSystemChanged value) =&gt; {...},
    ///     (BetaCacheMissToolsChanged value) =&gt; {...},
    ///     (BetaCacheMissMessagesChanged value) =&gt; {...},
    ///     (BetaCacheMissPreviousMessageNotFound value) =&gt; {...},
    ///     (BetaCacheMissUnavailable value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaCacheMissModelChanged, T> modelChanged,
        System::Func<BetaCacheMissSystemChanged, T> systemChanged,
        System::Func<BetaCacheMissToolsChanged, T> toolsChanged,
        System::Func<BetaCacheMissMessagesChanged, T> messagesChanged,
        System::Func<BetaCacheMissPreviousMessageNotFound, T> previousMessageNotFound,
        System::Func<BetaCacheMissUnavailable, T> unavailable
    )
    {
        return this.Value switch
        {
            BetaCacheMissModelChanged value => modelChanged(value),
            BetaCacheMissSystemChanged value => systemChanged(value),
            BetaCacheMissToolsChanged value => toolsChanged(value),
            BetaCacheMissMessagesChanged value => messagesChanged(value),
            BetaCacheMissPreviousMessageNotFound value => previousMessageNotFound(value),
            BetaCacheMissUnavailable value => unavailable(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaCacheMissReason"
            ),
        };
    }

    public static implicit operator BetaCacheMissReason(BetaCacheMissModelChanged value) =>
        new(value);

    public static implicit operator BetaCacheMissReason(BetaCacheMissSystemChanged value) =>
        new(value);

    public static implicit operator BetaCacheMissReason(BetaCacheMissToolsChanged value) =>
        new(value);

    public static implicit operator BetaCacheMissReason(BetaCacheMissMessagesChanged value) =>
        new(value);

    public static implicit operator BetaCacheMissReason(
        BetaCacheMissPreviousMessageNotFound value
    ) => new(value);

    public static implicit operator BetaCacheMissReason(BetaCacheMissUnavailable value) =>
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
                "Data did not match any variant of BetaCacheMissReason"
            );
        }
        this.Switch(
            (modelChanged) => modelChanged.Validate(),
            (systemChanged) => systemChanged.Validate(),
            (toolsChanged) => toolsChanged.Validate(),
            (messagesChanged) => messagesChanged.Validate(),
            (previousMessageNotFound) => previousMessageNotFound.Validate(),
            (unavailable) => unavailable.Validate()
        );
    }

    public virtual bool Equals(BetaCacheMissReason? other) =>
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
            BetaCacheMissModelChanged _ => 0,
            BetaCacheMissSystemChanged _ => 1,
            BetaCacheMissToolsChanged _ => 2,
            BetaCacheMissMessagesChanged _ => 3,
            BetaCacheMissPreviousMessageNotFound _ => 4,
            BetaCacheMissUnavailable _ => 5,
            _ => -1,
        };
    }
}

sealed class BetaCacheMissReasonConverter : JsonConverter<BetaCacheMissReason>
{
    public override BetaCacheMissReason? Read(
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
            case "model_changed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCacheMissModelChanged>(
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
            case "system_changed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCacheMissSystemChanged>(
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
            case "tools_changed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCacheMissToolsChanged>(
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
            case "messages_changed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCacheMissMessagesChanged>(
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
            case "previous_message_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCacheMissPreviousMessageNotFound>(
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
            case "unavailable":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCacheMissUnavailable>(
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
                return new BetaCacheMissReason(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaCacheMissReason value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaCacheMissReasonTypeConverter))]
public enum BetaCacheMissReasonType
{
    ModelChanged = 0,
    SystemChanged = 1,
    ToolsChanged = 2,
    MessagesChanged = 3,
    PreviousMessageNotFound = 4,
    Unavailable = 5,
}

sealed class BetaCacheMissReasonTypeConverter : JsonConverter<BetaCacheMissReasonType>
{
    public override BetaCacheMissReasonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "model_changed" => BetaCacheMissReasonType.ModelChanged,
            "system_changed" => BetaCacheMissReasonType.SystemChanged,
            "tools_changed" => BetaCacheMissReasonType.ToolsChanged,
            "messages_changed" => BetaCacheMissReasonType.MessagesChanged,
            "previous_message_not_found" => BetaCacheMissReasonType.PreviousMessageNotFound,
            "unavailable" => BetaCacheMissReasonType.Unavailable,
            _ => (BetaCacheMissReasonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaCacheMissReasonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaCacheMissReasonType.ModelChanged => "model_changed",
                BetaCacheMissReasonType.SystemChanged => "system_changed",
                BetaCacheMissReasonType.ToolsChanged => "tools_changed",
                BetaCacheMissReasonType.MessagesChanged => "messages_changed",
                BetaCacheMissReasonType.PreviousMessageNotFound => "previous_message_not_found",
                BetaCacheMissReasonType.Unavailable => "unavailable",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
