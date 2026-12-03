using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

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
[JsonConverter(typeof(ThinkingConfigParamConverter))]
public record class ThinkingConfigParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ThinkingConfigParamType> Type
    {
        get
        {
            return this.Value switch
            {
                ThinkingConfigEnabled _ => ThinkingConfigParamType.Enabled,
                ThinkingConfigDisabled _ => ThinkingConfigParamType.Disabled,
                ThinkingConfigBetweenTools _ => ThinkingConfigParamType.BetweenTools,
                ThinkingConfigAdaptive _ => ThinkingConfigParamType.Adaptive,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ThinkingConfigParamType>
                >(this.Json, "type"),
            };
        }
    }

    public ThinkingConfigParam(ThinkingConfigEnabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ThinkingConfigParam(ThinkingConfigDisabled value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ThinkingConfigParam(ThinkingConfigBetweenTools value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ThinkingConfigParam(ThinkingConfigAdaptive value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ThinkingConfigParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingConfigEnabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnabled(out var value)) {
    ///     // `value` is of type `ThinkingConfigEnabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnabled([NotNullWhen(true)] out ThinkingConfigEnabled? value)
    {
        value = this.Value as ThinkingConfigEnabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingConfigDisabled"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisabled(out var value)) {
    ///     // `value` is of type `ThinkingConfigDisabled`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisabled([NotNullWhen(true)] out ThinkingConfigDisabled? value)
    {
        value = this.Value as ThinkingConfigDisabled;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingConfigBetweenTools"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetweenTools(out var value)) {
    ///     // `value` is of type `ThinkingConfigBetweenTools`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetweenTools([NotNullWhen(true)] out ThinkingConfigBetweenTools? value)
    {
        value = this.Value as ThinkingConfigBetweenTools;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ThinkingConfigAdaptive"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAdaptive(out var value)) {
    ///     // `value` is of type `ThinkingConfigAdaptive`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAdaptive([NotNullWhen(true)] out ThinkingConfigAdaptive? value)
    {
        value = this.Value as ThinkingConfigAdaptive;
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
    ///     (ThinkingConfigEnabled value) =&gt; {...},
    ///     (ThinkingConfigDisabled value) =&gt; {...},
    ///     (ThinkingConfigBetweenTools value) =&gt; {...},
    ///     (ThinkingConfigAdaptive value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ThinkingConfigEnabled> enabled,
        System::Action<ThinkingConfigDisabled> disabled,
        System::Action<ThinkingConfigBetweenTools> betweenTools,
        System::Action<ThinkingConfigAdaptive> adaptive
    )
    {
        switch (this.Value)
        {
            case ThinkingConfigEnabled value:
                enabled(value);
                break;
            case ThinkingConfigDisabled value:
                disabled(value);
                break;
            case ThinkingConfigBetweenTools value:
                betweenTools(value);
                break;
            case ThinkingConfigAdaptive value:
                adaptive(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ThinkingConfigParam"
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
    ///     (ThinkingConfigEnabled value) =&gt; {...},
    ///     (ThinkingConfigDisabled value) =&gt; {...},
    ///     (ThinkingConfigBetweenTools value) =&gt; {...},
    ///     (ThinkingConfigAdaptive value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ThinkingConfigEnabled, T> enabled,
        System::Func<ThinkingConfigDisabled, T> disabled,
        System::Func<ThinkingConfigBetweenTools, T> betweenTools,
        System::Func<ThinkingConfigAdaptive, T> adaptive
    )
    {
        return this.Value switch
        {
            ThinkingConfigEnabled value => enabled(value),
            ThinkingConfigDisabled value => disabled(value),
            ThinkingConfigBetweenTools value => betweenTools(value),
            ThinkingConfigAdaptive value => adaptive(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ThinkingConfigParam"
            ),
        };
    }

    public static implicit operator ThinkingConfigParam(ThinkingConfigEnabled value) => new(value);

    public static implicit operator ThinkingConfigParam(ThinkingConfigDisabled value) => new(value);

    public static implicit operator ThinkingConfigParam(ThinkingConfigBetweenTools value) =>
        new(value);

    public static implicit operator ThinkingConfigParam(ThinkingConfigAdaptive value) => new(value);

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
                "Data did not match any variant of ThinkingConfigParam"
            );
        }
        this.Switch(
            (enabled) => enabled.Validate(),
            (disabled) => disabled.Validate(),
            (betweenTools) => betweenTools.Validate(),
            (adaptive) => adaptive.Validate()
        );
    }

    public virtual bool Equals(ThinkingConfigParam? other) =>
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
            ThinkingConfigEnabled _ => 0,
            ThinkingConfigDisabled _ => 1,
            ThinkingConfigBetweenTools _ => 2,
            ThinkingConfigAdaptive _ => 3,
            _ => -1,
        };
    }
}

sealed class ThinkingConfigParamConverter : JsonConverter<ThinkingConfigParam>
{
    public override ThinkingConfigParam? Read(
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
                    var deserialized = JsonSerializer.Deserialize<ThinkingConfigEnabled>(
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
                    var deserialized = JsonSerializer.Deserialize<ThinkingConfigDisabled>(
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
                    var deserialized = JsonSerializer.Deserialize<ThinkingConfigBetweenTools>(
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
                    var deserialized = JsonSerializer.Deserialize<ThinkingConfigAdaptive>(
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
                return new ThinkingConfigParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ThinkingConfigParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ThinkingConfigParamTypeConverter))]
public enum ThinkingConfigParamType
{
    Enabled = 0,
    Disabled = 1,
    BetweenTools = 2,
    Adaptive = 3,
}

sealed class ThinkingConfigParamTypeConverter : JsonConverter<ThinkingConfigParamType>
{
    public override ThinkingConfigParamType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enabled" => ThinkingConfigParamType.Enabled,
            "disabled" => ThinkingConfigParamType.Disabled,
            "between_tools" => ThinkingConfigParamType.BetweenTools,
            "adaptive" => ThinkingConfigParamType.Adaptive,
            _ => (ThinkingConfigParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ThinkingConfigParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ThinkingConfigParamType.Enabled => "enabled",
                ThinkingConfigParamType.Disabled => "disabled",
                ThinkingConfigParamType.BetweenTools => "between_tools",
                ThinkingConfigParamType.Adaptive => "adaptive",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
