using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaRawContentBlockDeltaConverter))]
public record class BetaRawContentBlockDelta : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaRawContentBlockDeltaType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaTextDelta _ => BetaRawContentBlockDeltaType.TextDelta,
                BetaInputJsonDelta _ => BetaRawContentBlockDeltaType.InputJsonDelta,
                BetaCitationsDelta _ => BetaRawContentBlockDeltaType.CitationsDelta,
                BetaThinkingDelta _ => BetaRawContentBlockDeltaType.ThinkingDelta,
                BetaSignatureDelta _ => BetaRawContentBlockDeltaType.SignatureDelta,
                BetaCompactionContentBlockDelta _ => BetaRawContentBlockDeltaType.CompactionDelta,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaRawContentBlockDeltaType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaRawContentBlockDelta(BetaTextDelta value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(BetaInputJsonDelta value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(BetaCitationsDelta value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(BetaThinkingDelta value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(BetaSignatureDelta value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(
        BetaCompactionContentBlockDelta value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaRawContentBlockDelta(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTextDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `BetaTextDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out BetaTextDelta? value)
    {
        value = this.Value as BetaTextDelta;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaInputJsonDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInputJson(out var value)) {
    ///     // `value` is of type `BetaInputJsonDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInputJson([NotNullWhen(true)] out BetaInputJsonDelta? value)
    {
        value = this.Value as BetaInputJsonDelta;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCitationsDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCitations(out var value)) {
    ///     // `value` is of type `BetaCitationsDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCitations([NotNullWhen(true)] out BetaCitationsDelta? value)
    {
        value = this.Value as BetaCitationsDelta;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThinking(out var value)) {
    ///     // `value` is of type `BetaThinkingDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThinking([NotNullWhen(true)] out BetaThinkingDelta? value)
    {
        value = this.Value as BetaThinkingDelta;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSignatureDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSignature(out var value)) {
    ///     // `value` is of type `BetaSignatureDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSignature([NotNullWhen(true)] out BetaSignatureDelta? value)
    {
        value = this.Value as BetaSignatureDelta;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCompactionContentBlockDelta"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompaction(out var value)) {
    ///     // `value` is of type `BetaCompactionContentBlockDelta`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompaction([NotNullWhen(true)] out BetaCompactionContentBlockDelta? value)
    {
        value = this.Value as BetaCompactionContentBlockDelta;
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
    ///     (BetaTextDelta value) =&gt; {...},
    ///     (BetaInputJsonDelta value) =&gt; {...},
    ///     (BetaCitationsDelta value) =&gt; {...},
    ///     (BetaThinkingDelta value) =&gt; {...},
    ///     (BetaSignatureDelta value) =&gt; {...},
    ///     (BetaCompactionContentBlockDelta value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaTextDelta> text,
        System::Action<BetaInputJsonDelta> inputJson,
        System::Action<BetaCitationsDelta> citations,
        System::Action<BetaThinkingDelta> thinking,
        System::Action<BetaSignatureDelta> signature,
        System::Action<BetaCompactionContentBlockDelta> compaction
    )
    {
        switch (this.Value)
        {
            case BetaTextDelta value:
                text(value);
                break;
            case BetaInputJsonDelta value:
                inputJson(value);
                break;
            case BetaCitationsDelta value:
                citations(value);
                break;
            case BetaThinkingDelta value:
                thinking(value);
                break;
            case BetaSignatureDelta value:
                signature(value);
                break;
            case BetaCompactionContentBlockDelta value:
                compaction(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaRawContentBlockDelta"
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
    ///     (BetaTextDelta value) =&gt; {...},
    ///     (BetaInputJsonDelta value) =&gt; {...},
    ///     (BetaCitationsDelta value) =&gt; {...},
    ///     (BetaThinkingDelta value) =&gt; {...},
    ///     (BetaSignatureDelta value) =&gt; {...},
    ///     (BetaCompactionContentBlockDelta value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaTextDelta, T> text,
        System::Func<BetaInputJsonDelta, T> inputJson,
        System::Func<BetaCitationsDelta, T> citations,
        System::Func<BetaThinkingDelta, T> thinking,
        System::Func<BetaSignatureDelta, T> signature,
        System::Func<BetaCompactionContentBlockDelta, T> compaction
    )
    {
        return this.Value switch
        {
            BetaTextDelta value => text(value),
            BetaInputJsonDelta value => inputJson(value),
            BetaCitationsDelta value => citations(value),
            BetaThinkingDelta value => thinking(value),
            BetaSignatureDelta value => signature(value),
            BetaCompactionContentBlockDelta value => compaction(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaRawContentBlockDelta"
            ),
        };
    }

    public static implicit operator BetaRawContentBlockDelta(BetaTextDelta value) => new(value);

    public static implicit operator BetaRawContentBlockDelta(BetaInputJsonDelta value) =>
        new(value);

    public static implicit operator BetaRawContentBlockDelta(BetaCitationsDelta value) =>
        new(value);

    public static implicit operator BetaRawContentBlockDelta(BetaThinkingDelta value) => new(value);

    public static implicit operator BetaRawContentBlockDelta(BetaSignatureDelta value) =>
        new(value);

    public static implicit operator BetaRawContentBlockDelta(
        BetaCompactionContentBlockDelta value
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
                "Data did not match any variant of BetaRawContentBlockDelta"
            );
        }
        this.Switch(
            (text) => text.Validate(),
            (inputJson) => inputJson.Validate(),
            (citations) => citations.Validate(),
            (thinking) => thinking.Validate(),
            (signature) => signature.Validate(),
            (compaction) => compaction.Validate()
        );
    }

    public virtual bool Equals(BetaRawContentBlockDelta? other) =>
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
            BetaTextDelta _ => 0,
            BetaInputJsonDelta _ => 1,
            BetaCitationsDelta _ => 2,
            BetaThinkingDelta _ => 3,
            BetaSignatureDelta _ => 4,
            BetaCompactionContentBlockDelta _ => 5,
            _ => -1,
        };
    }
}

sealed class BetaRawContentBlockDeltaConverter : JsonConverter<BetaRawContentBlockDelta>
{
    public override BetaRawContentBlockDelta? Read(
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
            case "text_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTextDelta>(element, options);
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
            case "input_json_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaInputJsonDelta>(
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
            case "citations_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCitationsDelta>(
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
            case "thinking_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingDelta>(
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
            case "signature_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaSignatureDelta>(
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
            case "compaction_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCompactionContentBlockDelta>(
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
                return new BetaRawContentBlockDelta(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRawContentBlockDelta value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaRawContentBlockDeltaTypeConverter))]
public enum BetaRawContentBlockDeltaType
{
    TextDelta = 0,
    InputJsonDelta = 1,
    CitationsDelta = 2,
    ThinkingDelta = 3,
    SignatureDelta = 4,
    CompactionDelta = 5,
}

sealed class BetaRawContentBlockDeltaTypeConverter : JsonConverter<BetaRawContentBlockDeltaType>
{
    public override BetaRawContentBlockDeltaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text_delta" => BetaRawContentBlockDeltaType.TextDelta,
            "input_json_delta" => BetaRawContentBlockDeltaType.InputJsonDelta,
            "citations_delta" => BetaRawContentBlockDeltaType.CitationsDelta,
            "thinking_delta" => BetaRawContentBlockDeltaType.ThinkingDelta,
            "signature_delta" => BetaRawContentBlockDeltaType.SignatureDelta,
            "compaction_delta" => BetaRawContentBlockDeltaType.CompactionDelta,
            _ => (BetaRawContentBlockDeltaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaRawContentBlockDeltaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaRawContentBlockDeltaType.TextDelta => "text_delta",
                BetaRawContentBlockDeltaType.InputJsonDelta => "input_json_delta",
                BetaRawContentBlockDeltaType.CitationsDelta => "citations_delta",
                BetaRawContentBlockDeltaType.ThinkingDelta => "thinking_delta",
                BetaRawContentBlockDeltaType.SignatureDelta => "signature_delta",
                BetaRawContentBlockDeltaType.CompactionDelta => "compaction_delta",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
