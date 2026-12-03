using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// One entry in the `fallbacks` chain on a `/v1/messages` request.
///
/// <para>`model` is required. The override fields (`max_tokens`, `thinking`, `output_config`,
/// and `speed`) set the corresponding parameter for this attempt only and are validated
/// as if the request were made to `model`. Any other key is rejected at parse time.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaFallbackParam, BetaFallbackParamFromRaw>))]
public sealed record class BetaFallbackParam : JsonModel
{
    /// <summary>
    /// The model that will complete your prompt.
    ///
    /// <para>See [models](https://docs.anthropic.com/en/docs/models-overview) for
    /// additional details and options.</para>
    /// </summary>
    public required ApiEnum<string, Model> Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Model>>("model");
        }
        init { this._rawData.Set("model", value); }
    }

    /// <summary>
    /// The `max_tokens` for the fallback attempt that uses this `fallbacks` entry's
    /// `model`, in place of the request's `max_tokens`. If you leave it out or set
    /// it to `null`, the attempt uses the request's `max_tokens`.
    ///
    /// <para>See the [refusals and fallback guide](https://platform.claude.com/docs/en/build-with-claude/refusals-and-fallback#naming-your-own-fallback-models)
    /// to learn more about fallback entries.</para>
    /// </summary>
    public long? MaxTokens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("max_tokens");
        }
        init { this._rawData.Set("max_tokens", value); }
    }

    /// <summary>
    /// Output parameters for the fallback attempt that uses this `fallbacks` entry's
    /// `model`, combined with the request's `output_config` one field at a time.
    ///
    /// <para>- `format`: If you leave it out, the attempt uses the request's `format`.
    /// If you set it to `null`, the attempt runs without a format. - `effort`: If
    /// you leave it out, the attempt uses the request's `effort` when `model` supports
    /// that level with the attempt's `thinking`. If the request doesn't set `effort`,
    /// if `model` doesn't support the level, or if you set `effort` to `null`, the
    /// attempt runs at the default effort of `model`. - `task_budget`: If you leave
    /// it out, the attempt uses the request's `task_budget` when `model` accepts
    /// a task budget of that size. If the request doesn't set `task_budget`, if
    /// `model` doesn't accept it, or if you set `task_budget` to `null`, the attempt
    /// runs without a task budget.</para>
    ///
    /// <para>Set `output_config` to `null` to run the attempt without a format or
    /// a task budget, at the default effort of `model`.</para>
    ///
    /// <para>These rules apply with the `server-side-fallback-2026-07-01` beta header.</para>
    /// </summary>
    public BetaOutputConfig? OutputConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaOutputConfig>("output_config");
        }
        init { this._rawData.Set("output_config", value); }
    }

    /// <summary>
    /// The inference speed mode for the fallback attempt that uses this `fallbacks`
    /// entry's `model`. If you leave it out, the attempt runs at `fast` speed only
    /// when the request sets `speed` to `fast` and your organization can use fast
    /// mode on `model`.
    ///
    /// <para>Otherwise, or when you set this field to `null`, the attempt runs at
    /// `standard` speed.</para>
    ///
    /// <para>These rules apply with the `server-side-fallback-2026-07-01` beta header.</para>
    /// </summary>
    public ApiEnum<string, BetaFallbackParamSpeed>? Speed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaFallbackParamSpeed>>("speed");
        }
        init { this._rawData.Set("speed", value); }
    }

    /// <summary>
    /// The thinking configuration for the fallback attempt that uses this `fallbacks`
    /// entry's `model`. If you leave it out, the attempt uses the request's `thinking`
    /// when `model` supports that thinking `type`.
    ///
    /// <para>If you leave it out and the request's thinking `type` is `between_tools`
    /// but `model` doesn't support `between_tools`, the attempt uses `disabled` if
    /// `model` supports it. Otherwise, if `model` doesn't support the request's
    /// thinking `type`, if the request doesn't set `thinking`, or if you set this
    /// field to `null`, the attempt uses the thinking `type` that `model` uses when
    /// a request leaves out `thinking`. The request's `thinking.display` still applies
    /// where `model` allows it.</para>
    ///
    /// <para>These rules apply with the `server-side-fallback-2026-07-01` beta header.</para>
    /// </summary>
    public Thinking? Thinking
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Thinking>("thinking");
        }
        init { this._rawData.Set("thinking", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Model.Raw();
        _ = this.MaxTokens;
        this.OutputConfig?.Validate();
        this.Speed?.Validate();
        this.Thinking?.Validate();
    }

    public BetaFallbackParam() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaFallbackParam(BetaFallbackParam betaFallbackParam)
        : base(betaFallbackParam) { }
#pragma warning restore CS8618

    public BetaFallbackParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaFallbackParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaFallbackParamFromRaw.FromRawUnchecked"/>
    public static BetaFallbackParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaFallbackParam(ApiEnum<string, Model> model)
        : this()
    {
        this.Model = model;
    }
}

class BetaFallbackParamFromRaw : IFromRawJson<BetaFallbackParam>
{
    /// <inheritdoc/>
    public BetaFallbackParam FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaFallbackParam.FromRawUnchecked(rawData);
}

/// <summary>
/// The inference speed mode for the fallback attempt that uses this `fallbacks`
/// entry's `model`. If you leave it out, the attempt runs at `fast` speed only when
/// the request sets `speed` to `fast` and your organization can use fast mode on `model`.
///
/// <para>Otherwise, or when you set this field to `null`, the attempt runs at `standard` speed.</para>
///
/// <para>These rules apply with the `server-side-fallback-2026-07-01` beta header.</para>
/// </summary>
[JsonConverter(typeof(BetaFallbackParamSpeedConverter))]
public enum BetaFallbackParamSpeed
{
    Standard = 0,
    Fast = 1,
}

sealed class BetaFallbackParamSpeedConverter : JsonConverter<BetaFallbackParamSpeed>
{
    public override BetaFallbackParamSpeed Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "standard" => BetaFallbackParamSpeed.Standard,
            "fast" => BetaFallbackParamSpeed.Fast,
            _ => (BetaFallbackParamSpeed)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaFallbackParamSpeed value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaFallbackParamSpeed.Standard => "standard",
                BetaFallbackParamSpeed.Fast => "fast",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The thinking configuration for the fallback attempt that uses this `fallbacks`
/// entry's `model`. If you leave it out, the attempt uses the request's `thinking`
/// when `model` supports that thinking `type`.
///
/// <para>If you leave it out and the request's thinking `type` is `between_tools`
/// but `model` doesn't support `between_tools`, the attempt uses `disabled` if `model`
/// supports it. Otherwise, if `model` doesn't support the request's thinking `type`,
/// if the request doesn't set `thinking`, or if you set this field to `null`, the
/// attempt uses the thinking `type` that `model` uses when a request leaves out
/// `thinking`. The request's `thinking.display` still applies where `model` allows it.</para>
///
/// <para>These rules apply with the `server-side-fallback-2026-07-01` beta header.</para>
/// </summary>
[JsonConverter(typeof(ThinkingConverter))]
public record class Thinking : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ThinkingType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaThinkingConfigEnabled _ => ThinkingType.Enabled,
                BetaThinkingConfigDisabled _ => ThinkingType.Disabled,
                BetaThinkingConfigBetweenTools _ => ThinkingType.BetweenTools,
                BetaThinkingConfigAdaptive _ => ThinkingType.Adaptive,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, ThinkingType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public BetaThinkingBlockBinding? BlockBinding
    {
        get
        {
            return this.Value switch
            {
                BetaThinkingConfigEnabled x => x.BlockBinding,
                BetaThinkingConfigDisabled _ => null,
                BetaThinkingConfigBetweenTools _ => null,
                BetaThinkingConfigAdaptive x => x.BlockBinding,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaThinkingBlockBinding>(
                    this.Json,
                    "block_binding"
                ),
            };
        }
    }

    public Thinking(BetaThinkingConfigEnabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Thinking(BetaThinkingConfigDisabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Thinking(BetaThinkingConfigBetweenTools value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Thinking(BetaThinkingConfigAdaptive value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Thinking(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingConfigEnabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaThinkingConfigEnabled(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigEnabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaThinkingConfigEnabled(
        [NotNullWhen(true)] out BetaThinkingConfigEnabled? value
    )
    {
        value = this.Value as BetaThinkingConfigEnabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingConfigDisabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaThinkingConfigDisabled(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigDisabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaThinkingConfigDisabled(
        [NotNullWhen(true)] out BetaThinkingConfigDisabled? value
    )
    {
        value = this.Value as BetaThinkingConfigDisabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingConfigBetweenTools"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaThinkingConfigBetweenTools(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigBetweenTools`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaThinkingConfigBetweenTools(
        [NotNullWhen(true)] out BetaThinkingConfigBetweenTools? value
    )
    {
        value = this.Value as BetaThinkingConfigBetweenTools;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaThinkingConfigAdaptive"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaThinkingConfigAdaptive(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigAdaptive`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaThinkingConfigAdaptive(
        [NotNullWhen(true)] out BetaThinkingConfigAdaptive? value
    )
    {
        value = this.Value as BetaThinkingConfigAdaptive;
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
    ///     (BetaThinkingConfigEnabled value) =&gt; {...},
    ///     (BetaThinkingConfigDisabled value) =&gt; {...},
    ///     (BetaThinkingConfigBetweenTools value) =&gt; {...},
    ///     (BetaThinkingConfigAdaptive value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaThinkingConfigEnabled> betaThinkingConfigEnabled,
        System::Action<BetaThinkingConfigDisabled> betaThinkingConfigDisabled,
        System::Action<BetaThinkingConfigBetweenTools> betaThinkingConfigBetweenTools,
        System::Action<BetaThinkingConfigAdaptive> betaThinkingConfigAdaptive
    )
    {
        switch (this.Value)
        {
            case BetaThinkingConfigEnabled value:
                betaThinkingConfigEnabled(value);
                break;
            case BetaThinkingConfigDisabled value:
                betaThinkingConfigDisabled(value);
                break;
            case BetaThinkingConfigBetweenTools value:
                betaThinkingConfigBetweenTools(value);
                break;
            case BetaThinkingConfigAdaptive value:
                betaThinkingConfigAdaptive(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of Thinking"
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
    ///     (BetaThinkingConfigEnabled value) =&gt; {...},
    ///     (BetaThinkingConfigDisabled value) =&gt; {...},
    ///     (BetaThinkingConfigBetweenTools value) =&gt; {...},
    ///     (BetaThinkingConfigAdaptive value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaThinkingConfigEnabled, T> betaThinkingConfigEnabled,
        System::Func<BetaThinkingConfigDisabled, T> betaThinkingConfigDisabled,
        System::Func<BetaThinkingConfigBetweenTools, T> betaThinkingConfigBetweenTools,
        System::Func<BetaThinkingConfigAdaptive, T> betaThinkingConfigAdaptive
    )
    {
        return this.Value switch
        {
            BetaThinkingConfigEnabled value => betaThinkingConfigEnabled(value),
            BetaThinkingConfigDisabled value => betaThinkingConfigDisabled(value),
            BetaThinkingConfigBetweenTools value => betaThinkingConfigBetweenTools(value),
            BetaThinkingConfigAdaptive value => betaThinkingConfigAdaptive(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Thinking"
            ),
        };
    }

    public static implicit operator Thinking(BetaThinkingConfigEnabled value) => new(value);

    public static implicit operator Thinking(BetaThinkingConfigDisabled value) => new(value);

    public static implicit operator Thinking(BetaThinkingConfigBetweenTools value) => new(value);

    public static implicit operator Thinking(BetaThinkingConfigAdaptive value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Thinking");
        }
        this.Switch(
            (betaThinkingConfigEnabled) => betaThinkingConfigEnabled.Validate(),
            (betaThinkingConfigDisabled) => betaThinkingConfigDisabled.Validate(),
            (betaThinkingConfigBetweenTools) => betaThinkingConfigBetweenTools.Validate(),
            (betaThinkingConfigAdaptive) => betaThinkingConfigAdaptive.Validate()
        );
    }

    public virtual bool Equals(Thinking? other) =>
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
            BetaThinkingConfigEnabled _ => 0,
            BetaThinkingConfigDisabled _ => 1,
            BetaThinkingConfigBetweenTools _ => 2,
            BetaThinkingConfigAdaptive _ => 3,
            _ => -1,
        };
    }
}

sealed class ThinkingConverter : JsonConverter<Thinking?>
{
    public override Thinking? Read(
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
            case "enabled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigEnabled>(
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
            case "disabled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigDisabled>(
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
            case "between_tools":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigBetweenTools>(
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
            case "adaptive":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigAdaptive>(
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
                return new Thinking(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        Thinking? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ThinkingTypeConverter))]
public enum ThinkingType
{
    Enabled = 0,
    Disabled = 1,
    BetweenTools = 2,
    Adaptive = 3,
}

sealed class ThinkingTypeConverter : JsonConverter<ThinkingType>
{
    public override ThinkingType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => ThinkingType.Enabled,
            "disabled" => ThinkingType.Disabled,
            "between_tools" => ThinkingType.BetweenTools,
            "adaptive" => ThinkingType.Adaptive,
            _ => (ThinkingType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ThinkingType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ThinkingType.Enabled => "enabled",
                ThinkingType.Disabled => "disabled",
                ThinkingType.BetweenTools => "between_tools",
                ThinkingType.Adaptive => "adaptive",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
