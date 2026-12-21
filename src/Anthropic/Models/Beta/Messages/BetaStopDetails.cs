using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaStopDetailsConverter))]
public record class BetaStopDetails : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaStopDetailsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaRefusalStopDetails _ => BetaStopDetailsType.Refusal,
                BetaPauseStopDetails _ => BetaStopDetailsType.PauseTurn,
                BetaMaxTokensStopDetails _ => BetaStopDetailsType.MaxTokens,
                BetaServerTimeoutStopDetails _ => BetaStopDetailsType.ServerTimeout,
                BetaEndTurnStopDetails _ => BetaStopDetailsType.EndTurn,
                BetaToolUseStopDetails _ => BetaStopDetailsType.ToolUse,
                BetaStopSequenceStopDetails _ => BetaStopDetailsType.StopSequence,
                BetaCompactionStopDetails _ => BetaStopDetailsType.Compaction,
                BetaModelContextWindowExceededStopDetails _ =>
                    BetaStopDetailsType.ModelContextWindowExceeded,
                BetaSchemaEnforcementFailedStopDetails _ =>
                    BetaStopDetailsType.SchemaEnforcementFailed,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaStopDetailsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaStopDetails(BetaRefusalStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaPauseStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaMaxTokensStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaServerTimeoutStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaEndTurnStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaToolUseStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaStopSequenceStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(BetaCompactionStopDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(
        BetaModelContextWindowExceededStopDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(
        BetaSchemaEnforcementFailedStopDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaStopDetails(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRefusalStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRefusal(out var value)) {
    ///     // `value` is of type `BetaRefusalStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRefusal([NotNullWhen(true)] out BetaRefusalStopDetails? value)
    {
        value = this.Value as BetaRefusalStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPauseStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPause(out var value)) {
    ///     // `value` is of type `BetaPauseStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPause([NotNullWhen(true)] out BetaPauseStopDetails? value)
    {
        value = this.Value as BetaPauseStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMaxTokensStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMaxTokens(out var value)) {
    ///     // `value` is of type `BetaMaxTokensStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMaxTokens([NotNullWhen(true)] out BetaMaxTokensStopDetails? value)
    {
        value = this.Value as BetaMaxTokensStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaServerTimeoutStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickServerTimeout(out var value)) {
    ///     // `value` is of type `BetaServerTimeoutStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickServerTimeout([NotNullWhen(true)] out BetaServerTimeoutStopDetails? value)
    {
        value = this.Value as BetaServerTimeoutStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaEndTurnStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEndTurn(out var value)) {
    ///     // `value` is of type `BetaEndTurnStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEndTurn([NotNullWhen(true)] out BetaEndTurnStopDetails? value)
    {
        value = this.Value as BetaEndTurnStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolUseStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolUse(out var value)) {
    ///     // `value` is of type `BetaToolUseStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolUse([NotNullWhen(true)] out BetaToolUseStopDetails? value)
    {
        value = this.Value as BetaToolUseStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStopSequenceStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSequence(out var value)) {
    ///     // `value` is of type `BetaStopSequenceStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSequence([NotNullWhen(true)] out BetaStopSequenceStopDetails? value)
    {
        value = this.Value as BetaStopSequenceStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCompactionStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompaction(out var value)) {
    ///     // `value` is of type `BetaCompactionStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompaction([NotNullWhen(true)] out BetaCompactionStopDetails? value)
    {
        value = this.Value as BetaCompactionStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaModelContextWindowExceededStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickModelContextWindowExceeded(out var value)) {
    ///     // `value` is of type `BetaModelContextWindowExceededStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickModelContextWindowExceeded(
        [NotNullWhen(true)] out BetaModelContextWindowExceededStopDetails? value
    )
    {
        value = this.Value as BetaModelContextWindowExceededStopDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSchemaEnforcementFailedStopDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSchemaEnforcementFailed(out var value)) {
    ///     // `value` is of type `BetaSchemaEnforcementFailedStopDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSchemaEnforcementFailed(
        [NotNullWhen(true)] out BetaSchemaEnforcementFailedStopDetails? value
    )
    {
        value = this.Value as BetaSchemaEnforcementFailedStopDetails;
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
    ///     (BetaRefusalStopDetails value) =&gt; {...},
    ///     (BetaPauseStopDetails value) =&gt; {...},
    ///     (BetaMaxTokensStopDetails value) =&gt; {...},
    ///     (BetaServerTimeoutStopDetails value) =&gt; {...},
    ///     (BetaEndTurnStopDetails value) =&gt; {...},
    ///     (BetaToolUseStopDetails value) =&gt; {...},
    ///     (BetaStopSequenceStopDetails value) =&gt; {...},
    ///     (BetaCompactionStopDetails value) =&gt; {...},
    ///     (BetaModelContextWindowExceededStopDetails value) =&gt; {...},
    ///     (BetaSchemaEnforcementFailedStopDetails value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaRefusalStopDetails> refusal,
        System::Action<BetaPauseStopDetails> pause,
        System::Action<BetaMaxTokensStopDetails> maxTokens,
        System::Action<BetaServerTimeoutStopDetails> serverTimeout,
        System::Action<BetaEndTurnStopDetails> endTurn,
        System::Action<BetaToolUseStopDetails> toolUse,
        System::Action<BetaStopSequenceStopDetails> sequence,
        System::Action<BetaCompactionStopDetails> compaction,
        System::Action<BetaModelContextWindowExceededStopDetails> modelContextWindowExceeded,
        System::Action<BetaSchemaEnforcementFailedStopDetails> schemaEnforcementFailed
    )
    {
        switch (this.Value)
        {
            case BetaRefusalStopDetails value:
                refusal(value);
                break;
            case BetaPauseStopDetails value:
                pause(value);
                break;
            case BetaMaxTokensStopDetails value:
                maxTokens(value);
                break;
            case BetaServerTimeoutStopDetails value:
                serverTimeout(value);
                break;
            case BetaEndTurnStopDetails value:
                endTurn(value);
                break;
            case BetaToolUseStopDetails value:
                toolUse(value);
                break;
            case BetaStopSequenceStopDetails value:
                sequence(value);
                break;
            case BetaCompactionStopDetails value:
                compaction(value);
                break;
            case BetaModelContextWindowExceededStopDetails value:
                modelContextWindowExceeded(value);
                break;
            case BetaSchemaEnforcementFailedStopDetails value:
                schemaEnforcementFailed(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaStopDetails"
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
    ///     (BetaRefusalStopDetails value) =&gt; {...},
    ///     (BetaPauseStopDetails value) =&gt; {...},
    ///     (BetaMaxTokensStopDetails value) =&gt; {...},
    ///     (BetaServerTimeoutStopDetails value) =&gt; {...},
    ///     (BetaEndTurnStopDetails value) =&gt; {...},
    ///     (BetaToolUseStopDetails value) =&gt; {...},
    ///     (BetaStopSequenceStopDetails value) =&gt; {...},
    ///     (BetaCompactionStopDetails value) =&gt; {...},
    ///     (BetaModelContextWindowExceededStopDetails value) =&gt; {...},
    ///     (BetaSchemaEnforcementFailedStopDetails value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaRefusalStopDetails, T> refusal,
        System::Func<BetaPauseStopDetails, T> pause,
        System::Func<BetaMaxTokensStopDetails, T> maxTokens,
        System::Func<BetaServerTimeoutStopDetails, T> serverTimeout,
        System::Func<BetaEndTurnStopDetails, T> endTurn,
        System::Func<BetaToolUseStopDetails, T> toolUse,
        System::Func<BetaStopSequenceStopDetails, T> sequence,
        System::Func<BetaCompactionStopDetails, T> compaction,
        System::Func<BetaModelContextWindowExceededStopDetails, T> modelContextWindowExceeded,
        System::Func<BetaSchemaEnforcementFailedStopDetails, T> schemaEnforcementFailed
    )
    {
        return this.Value switch
        {
            BetaRefusalStopDetails value => refusal(value),
            BetaPauseStopDetails value => pause(value),
            BetaMaxTokensStopDetails value => maxTokens(value),
            BetaServerTimeoutStopDetails value => serverTimeout(value),
            BetaEndTurnStopDetails value => endTurn(value),
            BetaToolUseStopDetails value => toolUse(value),
            BetaStopSequenceStopDetails value => sequence(value),
            BetaCompactionStopDetails value => compaction(value),
            BetaModelContextWindowExceededStopDetails value => modelContextWindowExceeded(value),
            BetaSchemaEnforcementFailedStopDetails value => schemaEnforcementFailed(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaStopDetails"
            ),
        };
    }

    public static implicit operator BetaStopDetails(BetaRefusalStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(BetaPauseStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(BetaMaxTokensStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(BetaServerTimeoutStopDetails value) =>
        new(value);

    public static implicit operator BetaStopDetails(BetaEndTurnStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(BetaToolUseStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(BetaStopSequenceStopDetails value) =>
        new(value);

    public static implicit operator BetaStopDetails(BetaCompactionStopDetails value) => new(value);

    public static implicit operator BetaStopDetails(
        BetaModelContextWindowExceededStopDetails value
    ) => new(value);

    public static implicit operator BetaStopDetails(BetaSchemaEnforcementFailedStopDetails value) =>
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
                "Data did not match any variant of BetaStopDetails"
            );
        }
        this.Switch(
            (refusal) => refusal.Validate(),
            (pause) => pause.Validate(),
            (maxTokens) => maxTokens.Validate(),
            (serverTimeout) => serverTimeout.Validate(),
            (endTurn) => endTurn.Validate(),
            (toolUse) => toolUse.Validate(),
            (sequence) => sequence.Validate(),
            (compaction) => compaction.Validate(),
            (modelContextWindowExceeded) => modelContextWindowExceeded.Validate(),
            (schemaEnforcementFailed) => schemaEnforcementFailed.Validate()
        );
    }

    public virtual bool Equals(BetaStopDetails? other) =>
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
            BetaRefusalStopDetails _ => 0,
            BetaPauseStopDetails _ => 1,
            BetaMaxTokensStopDetails _ => 2,
            BetaServerTimeoutStopDetails _ => 3,
            BetaEndTurnStopDetails _ => 4,
            BetaToolUseStopDetails _ => 5,
            BetaStopSequenceStopDetails _ => 6,
            BetaCompactionStopDetails _ => 7,
            BetaModelContextWindowExceededStopDetails _ => 8,
            BetaSchemaEnforcementFailedStopDetails _ => 9,
            _ => -1,
        };
    }
}

sealed class BetaStopDetailsConverter : JsonConverter<BetaStopDetails>
{
    public override BetaStopDetails? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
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
            case "refusal":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRefusalStopDetails>(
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
            case "pause_turn":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaPauseStopDetails>(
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
            case "max_tokens":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaMaxTokensStopDetails>(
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
            case "server_timeout":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaServerTimeoutStopDetails>(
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
            case "end_turn":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaEndTurnStopDetails>(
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
            case "tool_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolUseStopDetails>(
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
            case "stop_sequence":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaStopSequenceStopDetails>(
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
            case "compaction":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCompactionStopDetails>(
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
            case "model_context_window_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaModelContextWindowExceededStopDetails>(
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
            case "schema_enforcement_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSchemaEnforcementFailedStopDetails>(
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
                return new BetaStopDetails(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaStopDetails value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaStopDetailsTypeConverter))]
public enum BetaStopDetailsType
{
    Refusal = 117811672,
    PauseTurn = 1509223684,
    MaxTokens = 615415234,
    ServerTimeout = 129584179,
    EndTurn = 741332489,
    ToolUse = 391132939,
    StopSequence = 2038714588,
    Compaction = 1303449302,
    ModelContextWindowExceeded = 1850872432,
    SchemaEnforcementFailed = 938449583,
}

sealed class BetaStopDetailsTypeConverter : JsonConverter<BetaStopDetailsType>
{
    public override BetaStopDetailsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "refusal" => BetaStopDetailsType.Refusal,
            "pause_turn" => BetaStopDetailsType.PauseTurn,
            "max_tokens" => BetaStopDetailsType.MaxTokens,
            "server_timeout" => BetaStopDetailsType.ServerTimeout,
            "end_turn" => BetaStopDetailsType.EndTurn,
            "tool_use" => BetaStopDetailsType.ToolUse,
            "stop_sequence" => BetaStopDetailsType.StopSequence,
            "compaction" => BetaStopDetailsType.Compaction,
            "model_context_window_exceeded" => BetaStopDetailsType.ModelContextWindowExceeded,
            "schema_enforcement_failed" => BetaStopDetailsType.SchemaEnforcementFailed,
            _ => (BetaStopDetailsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaStopDetailsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaStopDetailsType.Refusal => "refusal",
                BetaStopDetailsType.PauseTurn => "pause_turn",
                BetaStopDetailsType.MaxTokens => "max_tokens",
                BetaStopDetailsType.ServerTimeout => "server_timeout",
                BetaStopDetailsType.EndTurn => "end_turn",
                BetaStopDetailsType.ToolUse => "tool_use",
                BetaStopDetailsType.StopSequence => "stop_sequence",
                BetaStopDetailsType.Compaction => "compaction",
                BetaStopDetailsType.ModelContextWindowExceeded => "model_context_window_exceeded",
                BetaStopDetailsType.SchemaEnforcementFailed => "schema_enforcement_failed",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
