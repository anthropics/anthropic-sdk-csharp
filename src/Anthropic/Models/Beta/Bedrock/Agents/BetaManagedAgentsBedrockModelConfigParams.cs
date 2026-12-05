using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An object that defines additional configuration control over model use
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockModelConfigParams,
        BetaManagedAgentsBedrockModelConfigParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockModelConfigParams : JsonModel
{
    /// <summary>
    /// The inference profile ID of the model, such as `us.anthropic.claude-sonnet-5-5`.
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
    /// How hard Claude works on each inference call. Accepts a bare level string
    /// (`"high"`) or `{"type": "high"}`. When omitted, the model's default level
    /// applies, if the model has one. An agent update that omits it and sends the
    /// stored model ID keeps the stored level, if the model still accepts that level.
    /// </summary>
    public Effort? Effort
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Effort>("effort");
        }
        init { this._rawData.Set("effort", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Effort?.Validate();
    }

    public BetaManagedAgentsBedrockModelConfigParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockModelConfigParams(
        BetaManagedAgentsBedrockModelConfigParams betaManagedAgentsBedrockModelConfigParams
    )
        : base(betaManagedAgentsBedrockModelConfigParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockModelConfigParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockModelConfigParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockModelConfigParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockModelConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockModelConfigParams(string id)
        : this()
    {
        this.ID = id;
    }
}

class BetaManagedAgentsBedrockModelConfigParamsFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockModelConfigParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockModelConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockModelConfigParams.FromRawUnchecked(rawData);
}

/// <summary>
/// How hard Claude works on each inference call. Accepts a bare level string (`"high"`)
/// or `{"type": "high"}`. When omitted, the model's default level applies, if the
/// model has one. An agent update that omits it and sends the stored model ID keeps
/// the stored level, if the model still accepts that level.
/// </summary>
[JsonConverter(typeof(EffortConverter))]
public record class Effort : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public JsonElement? Type
    {
        get
        {
            return this.Value switch
            {
                ApiEnum<string, BetaManagedAgentsEffortLevel> _ => null,
                Agents::BetaManagedAgentsEffortLow x => x.Type,
                Agents::BetaManagedAgentsEffortMedium x => x.Type,
                Agents::BetaManagedAgentsEffortHigh x => x.Type,
                Agents::BetaManagedAgentsEffortXhigh x => x.Type,
                Agents::BetaManagedAgentsEffortMax x => x.Type,
                _ => WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Effort(ApiEnum<string, BetaManagedAgentsEffortLevel> value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(Agents::BetaManagedAgentsEffortLow value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(Agents::BetaManagedAgentsEffortMedium value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(Agents::BetaManagedAgentsEffortHigh value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(Agents::BetaManagedAgentsEffortXhigh value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(Agents::BetaManagedAgentsEffortMax value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Effort(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiEnum{TRaw, TEnum}"/> with a <c>TRaw</c> of <c>string</c> and a <c>TEnum</c> of BetaManagedAgentsEffortLevel.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortLevel(out var value)) {
    ///     // `value` is of type `ApiEnum&lt;string, BetaManagedAgentsEffortLevel&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortLevel(
        [NotNullWhen(true)] out ApiEnum<string, BetaManagedAgentsEffortLevel>? value
    )
    {
        value = this.Value as ApiEnum<string, BetaManagedAgentsEffortLevel>;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsEffortLow"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortLow(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsEffortLow`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortLow(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsEffortLow? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsEffortLow;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsEffortMedium"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortMedium(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsEffortMedium`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortMedium(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsEffortMedium? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsEffortMedium;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsEffortHigh"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortHigh(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsEffortHigh`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortHigh(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsEffortHigh? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsEffortHigh;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsEffortXhigh"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortXhigh(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsEffortXhigh`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortXhigh(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsEffortXhigh? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsEffortXhigh;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsEffortMax"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsEffortMax(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsEffortMax`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsEffortMax(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsEffortMax? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsEffortMax;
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
    ///     (ApiEnum&lt;string, BetaManagedAgentsEffortLevel&gt; value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortLow value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortMedium value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortHigh value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortXhigh value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortMax value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<ApiEnum<string, BetaManagedAgentsEffortLevel>> betaManagedAgentsEffortLevel,
        Action<Agents::BetaManagedAgentsEffortLow> betaManagedAgentsEffortLow,
        Action<Agents::BetaManagedAgentsEffortMedium> betaManagedAgentsEffortMedium,
        Action<Agents::BetaManagedAgentsEffortHigh> betaManagedAgentsEffortHigh,
        Action<Agents::BetaManagedAgentsEffortXhigh> betaManagedAgentsEffortXhigh,
        Action<Agents::BetaManagedAgentsEffortMax> betaManagedAgentsEffortMax
    )
    {
        switch (this.Value)
        {
            case ApiEnum<string, BetaManagedAgentsEffortLevel> value:
                betaManagedAgentsEffortLevel(value);
                break;
            case Agents::BetaManagedAgentsEffortLow value:
                betaManagedAgentsEffortLow(value);
                break;
            case Agents::BetaManagedAgentsEffortMedium value:
                betaManagedAgentsEffortMedium(value);
                break;
            case Agents::BetaManagedAgentsEffortHigh value:
                betaManagedAgentsEffortHigh(value);
                break;
            case Agents::BetaManagedAgentsEffortXhigh value:
                betaManagedAgentsEffortXhigh(value);
                break;
            case Agents::BetaManagedAgentsEffortMax value:
                betaManagedAgentsEffortMax(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Effort");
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
    ///     (ApiEnum&lt;string, BetaManagedAgentsEffortLevel&gt; value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortLow value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortMedium value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortHigh value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortXhigh value) =&gt; {...},
    ///     (Agents::BetaManagedAgentsEffortMax value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<ApiEnum<string, BetaManagedAgentsEffortLevel>, T> betaManagedAgentsEffortLevel,
        Func<Agents::BetaManagedAgentsEffortLow, T> betaManagedAgentsEffortLow,
        Func<Agents::BetaManagedAgentsEffortMedium, T> betaManagedAgentsEffortMedium,
        Func<Agents::BetaManagedAgentsEffortHigh, T> betaManagedAgentsEffortHigh,
        Func<Agents::BetaManagedAgentsEffortXhigh, T> betaManagedAgentsEffortXhigh,
        Func<Agents::BetaManagedAgentsEffortMax, T> betaManagedAgentsEffortMax
    )
    {
        return this.Value switch
        {
            ApiEnum<string, BetaManagedAgentsEffortLevel> value => betaManagedAgentsEffortLevel(
                value
            ),
            Agents::BetaManagedAgentsEffortLow value => betaManagedAgentsEffortLow(value),
            Agents::BetaManagedAgentsEffortMedium value => betaManagedAgentsEffortMedium(value),
            Agents::BetaManagedAgentsEffortHigh value => betaManagedAgentsEffortHigh(value),
            Agents::BetaManagedAgentsEffortXhigh value => betaManagedAgentsEffortXhigh(value),
            Agents::BetaManagedAgentsEffortMax value => betaManagedAgentsEffortMax(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Effort"
            ),
        };
    }

    public static implicit operator Effort(ApiEnum<string, BetaManagedAgentsEffortLevel> value) =>
        new(value);

    public static implicit operator Effort(BetaManagedAgentsEffortLevel value) => new(value);

    public static implicit operator Effort(Agents::BetaManagedAgentsEffortLow value) => new(value);

    public static implicit operator Effort(Agents::BetaManagedAgentsEffortMedium value) =>
        new(value);

    public static implicit operator Effort(Agents::BetaManagedAgentsEffortHigh value) => new(value);

    public static implicit operator Effort(Agents::BetaManagedAgentsEffortXhigh value) =>
        new(value);

    public static implicit operator Effort(Agents::BetaManagedAgentsEffortMax value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Effort");
        }
        this.Switch(
            (betaManagedAgentsEffortLevel) => betaManagedAgentsEffortLevel.Validate(),
            (betaManagedAgentsEffortLow) => betaManagedAgentsEffortLow.Validate(),
            (betaManagedAgentsEffortMedium) => betaManagedAgentsEffortMedium.Validate(),
            (betaManagedAgentsEffortHigh) => betaManagedAgentsEffortHigh.Validate(),
            (betaManagedAgentsEffortXhigh) => betaManagedAgentsEffortXhigh.Validate(),
            (betaManagedAgentsEffortMax) => betaManagedAgentsEffortMax.Validate()
        );
    }

    public virtual bool Equals(Effort? other) =>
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
            ApiEnum<string, BetaManagedAgentsEffortLevel> _ => 0,
            Agents::BetaManagedAgentsEffortLow _ => 1,
            Agents::BetaManagedAgentsEffortMedium _ => 2,
            Agents::BetaManagedAgentsEffortHigh _ => 3,
            Agents::BetaManagedAgentsEffortXhigh _ => 4,
            Agents::BetaManagedAgentsEffortMax _ => 5,
            _ => -1,
        };
    }
}

sealed class EffortConverter : JsonConverter<Effort?>
{
    public override Effort? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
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
            case "low":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsEffortLow>(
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
            case "medium":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsEffortMedium>(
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
            case "high":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsEffortHigh>(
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
            case "xhigh":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsEffortXhigh>(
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
            case "max":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsEffortMax>(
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
                try
                {
                    var deserialized = JsonSerializer.Deserialize<
                        ApiEnum<string, BetaManagedAgentsEffortLevel>
                    >(element, options);
                    if (deserialized != null)
                    {
                        deserialized.Validate();
                        return new(deserialized, element);
                    }
                }
                catch (Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
                {
                    // ignore
                }

                return new(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Effort? value, JsonSerializerOptions options)
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

/// <summary>
/// How hard Claude works on each turn. Higher levels favor reasoning depth over latency.
/// Not all models accept every level; invalid combinations are rejected at create time.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsEffortLevelConverter))]
public enum BetaManagedAgentsEffortLevel
{
    /// <summary>
    /// Low effort. Favors latency over reasoning depth.
    /// </summary>
    Low = 455465860,

    /// <summary>
    /// Medium effort. Balances latency and reasoning depth.
    /// </summary>
    Medium = 812278919,

    /// <summary>
    /// High effort. Favors reasoning depth.
    /// </summary>
    High = 1522409804,

    /// <summary>
    /// Extra-high effort. Not all models accept this level.
    /// </summary>
    Xhigh = 189157938,

    /// <summary>
    /// Maximum effort. Favors reasoning depth over latency.
    /// </summary>
    Max = 1338369845,
}

sealed class BetaManagedAgentsEffortLevelConverter : JsonConverter<BetaManagedAgentsEffortLevel>
{
    public override BetaManagedAgentsEffortLevel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "low" => BetaManagedAgentsEffortLevel.Low,
            "medium" => BetaManagedAgentsEffortLevel.Medium,
            "high" => BetaManagedAgentsEffortLevel.High,
            "xhigh" => BetaManagedAgentsEffortLevel.Xhigh,
            "max" => BetaManagedAgentsEffortLevel.Max,
            _ => (BetaManagedAgentsEffortLevel)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsEffortLevel value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsEffortLevel.Low => "low",
                BetaManagedAgentsEffortLevel.Medium => "medium",
                BetaManagedAgentsEffortLevel.High => "high",
                BetaManagedAgentsEffortLevel.Xhigh => "xhigh",
                BetaManagedAgentsEffortLevel.Max => "max",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
