using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// Configuration for Claude's thinking.
///
/// <para>With `{"type": "adaptive"}`, Claude decides when and how much to think.
/// With `{"type": "enabled"}` (manual extended thinking), you set a `budget_tokens`
/// of at least 1,024. Thinking tokens count toward your `max_tokens` limit.</para>
///
/// <para>Which `type` values are accepted, and what happens when you omit `thinking`,
/// depend on the model. See [thinking](https://platform.claude.com/docs/en/build-with-claude/thinking#configuring-thinking)
/// for each model's behavior.</para>
/// </summary>
[JsonConverter(typeof(BetaThinkingConfigParamConverter))]
public record class BetaThinkingConfigParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaThinkingConfigParamType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaThinkingConfigEnabled _ => BetaThinkingConfigParamType.Enabled,
                BetaThinkingConfigDisabled _ => BetaThinkingConfigParamType.Disabled,
                BetaThinkingConfigBetweenTools _ => BetaThinkingConfigParamType.BetweenTools,
                BetaThinkingConfigAdaptive _ => BetaThinkingConfigParamType.Adaptive,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaThinkingConfigParamType>
                >(this.Json, "type"),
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

    public BetaThinkingConfigParam(BetaThinkingConfigEnabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaThinkingConfigParam(BetaThinkingConfigDisabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaThinkingConfigParam(
        BetaThinkingConfigBetweenTools value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaThinkingConfigParam(BetaThinkingConfigAdaptive value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaThinkingConfigParam(JsonElement element)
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
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigEnabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled([NotNullWhen(true)] out BetaThinkingConfigEnabled? value)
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
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigDisabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled([NotNullWhen(true)] out BetaThinkingConfigDisabled? value)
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
    /// if (instance.TryPickBetweenTools(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigBetweenTools`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetweenTools([NotNullWhen(true)] out BetaThinkingConfigBetweenTools? value)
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
    /// if (instance.TryPickAdaptive(out var value)) {
    ///     // `value` is of type `BetaThinkingConfigAdaptive`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAdaptive([NotNullWhen(true)] out BetaThinkingConfigAdaptive? value)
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
        System::Action<BetaThinkingConfigEnabled> enabled,
        System::Action<BetaThinkingConfigDisabled> disabled,
        System::Action<BetaThinkingConfigBetweenTools> betweenTools,
        System::Action<BetaThinkingConfigAdaptive> adaptive
    )
    {
        switch (this.Value)
        {
            case BetaThinkingConfigEnabled value:
                enabled(value);
                break;
            case BetaThinkingConfigDisabled value:
                disabled(value);
                break;
            case BetaThinkingConfigBetweenTools value:
                betweenTools(value);
                break;
            case BetaThinkingConfigAdaptive value:
                adaptive(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaThinkingConfigParam"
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
        System::Func<BetaThinkingConfigEnabled, T> enabled,
        System::Func<BetaThinkingConfigDisabled, T> disabled,
        System::Func<BetaThinkingConfigBetweenTools, T> betweenTools,
        System::Func<BetaThinkingConfigAdaptive, T> adaptive
    )
    {
        return this.Value switch
        {
            BetaThinkingConfigEnabled value => enabled(value),
            BetaThinkingConfigDisabled value => disabled(value),
            BetaThinkingConfigBetweenTools value => betweenTools(value),
            BetaThinkingConfigAdaptive value => adaptive(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaThinkingConfigParam"
            ),
        };
    }

    public static implicit operator BetaThinkingConfigParam(BetaThinkingConfigEnabled value) =>
        new(value);

    public static implicit operator BetaThinkingConfigParam(BetaThinkingConfigDisabled value) =>
        new(value);

    public static implicit operator BetaThinkingConfigParam(BetaThinkingConfigBetweenTools value) =>
        new(value);

    public static implicit operator BetaThinkingConfigParam(BetaThinkingConfigAdaptive value) =>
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
                "Data did not match any variant of BetaThinkingConfigParam"
            );
        }
        this.Switch(
            (enabled) => enabled.Validate(),
            (disabled) => disabled.Validate(),
            (betweenTools) => betweenTools.Validate(),
            (adaptive) => adaptive.Validate()
        );
    }

    public virtual bool Equals(BetaThinkingConfigParam? other) =>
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

sealed class BetaThinkingConfigParamConverter : JsonConverter<BetaThinkingConfigParam>
{
    public override BetaThinkingConfigParam? Read(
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
                return new BetaThinkingConfigParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaThinkingConfigParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaThinkingConfigParamTypeConverter))]
public enum BetaThinkingConfigParamType
{
    Enabled = 0,
    Disabled = 1,
    BetweenTools = 2,
    Adaptive = 3,
}

sealed class BetaThinkingConfigParamTypeConverter : JsonConverter<BetaThinkingConfigParamType>
{
    public override BetaThinkingConfigParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => BetaThinkingConfigParamType.Enabled,
            "disabled" => BetaThinkingConfigParamType.Disabled,
            "between_tools" => BetaThinkingConfigParamType.BetweenTools,
            "adaptive" => BetaThinkingConfigParamType.Adaptive,
            _ => (BetaThinkingConfigParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaThinkingConfigParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaThinkingConfigParamType.Enabled => "enabled",
                BetaThinkingConfigParamType.Disabled => "disabled",
                BetaThinkingConfigParamType.BetweenTools => "between_tools",
                BetaThinkingConfigParamType.Adaptive => "adaptive",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
