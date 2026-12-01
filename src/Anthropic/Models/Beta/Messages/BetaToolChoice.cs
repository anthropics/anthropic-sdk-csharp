using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// How the model should use the provided tools. The model can use a specific tool,
/// any available tool, decide by itself, or not use tools at all.
/// </summary>
[JsonConverter(typeof(BetaToolChoiceConverter))]
public record class BetaToolChoice : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaToolChoiceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaToolChoiceAuto _ => BetaToolChoiceType.Auto,
                BetaToolChoiceAny _ => BetaToolChoiceType.Any,
                BetaToolChoiceTool _ => BetaToolChoiceType.Tool,
                BetaToolChoiceNone _ => BetaToolChoiceType.None,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaToolChoiceType>
                >(this.Json, "type"),
            };
        }
    }

    public bool? DisableParallelToolUse
    {
        get
        {
            return this.Value switch
            {
                BetaToolChoiceAuto x => x.DisableParallelToolUse,
                BetaToolChoiceAny x => x.DisableParallelToolUse,
                BetaToolChoiceTool x => x.DisableParallelToolUse,
                BetaToolChoiceNone _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(
                    this.Json,
                    "disable_parallel_tool_use"
                ),
            };
        }
    }

    public BetaToolChoice(BetaToolChoiceAuto value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolChoice(BetaToolChoiceAny value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolChoice(BetaToolChoiceTool value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolChoice(BetaToolChoiceNone value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaToolChoice(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChoiceAuto"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAuto(out var value)) {
    ///     // `value` is of type `BetaToolChoiceAuto`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAuto([NotNullWhen(true)] out BetaToolChoiceAuto? value)
    {
        value = this.Value as BetaToolChoiceAuto;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChoiceAny"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAny(out var value)) {
    ///     // `value` is of type `BetaToolChoiceAny`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAny([NotNullWhen(true)] out BetaToolChoiceAny? value)
    {
        value = this.Value as BetaToolChoiceAny;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChoiceTool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool(out var value)) {
    ///     // `value` is of type `BetaToolChoiceTool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool([NotNullWhen(true)] out BetaToolChoiceTool? value)
    {
        value = this.Value as BetaToolChoiceTool;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaToolChoiceNone"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNone(out var value)) {
    ///     // `value` is of type `BetaToolChoiceNone`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNone([NotNullWhen(true)] out BetaToolChoiceNone? value)
    {
        value = this.Value as BetaToolChoiceNone;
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
    ///     (BetaToolChoiceAuto value) =&gt; {...},
    ///     (BetaToolChoiceAny value) =&gt; {...},
    ///     (BetaToolChoiceTool value) =&gt; {...},
    ///     (BetaToolChoiceNone value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaToolChoiceAuto> auto,
        System::Action<BetaToolChoiceAny> any,
        System::Action<BetaToolChoiceTool> tool,
        System::Action<BetaToolChoiceNone> none
    )
    {
        switch (this.Value)
        {
            case BetaToolChoiceAuto value:
                auto(value);
                break;
            case BetaToolChoiceAny value:
                any(value);
                break;
            case BetaToolChoiceTool value:
                tool(value);
                break;
            case BetaToolChoiceNone value:
                none(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaToolChoice"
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
    ///     (BetaToolChoiceAuto value) =&gt; {...},
    ///     (BetaToolChoiceAny value) =&gt; {...},
    ///     (BetaToolChoiceTool value) =&gt; {...},
    ///     (BetaToolChoiceNone value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaToolChoiceAuto, T> auto,
        System::Func<BetaToolChoiceAny, T> any,
        System::Func<BetaToolChoiceTool, T> tool,
        System::Func<BetaToolChoiceNone, T> none
    )
    {
        return this.Value switch
        {
            BetaToolChoiceAuto value => auto(value),
            BetaToolChoiceAny value => any(value),
            BetaToolChoiceTool value => tool(value),
            BetaToolChoiceNone value => none(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaToolChoice"
            ),
        };
    }

    public static implicit operator BetaToolChoice(BetaToolChoiceAuto value) => new(value);

    public static implicit operator BetaToolChoice(BetaToolChoiceAny value) => new(value);

    public static implicit operator BetaToolChoice(BetaToolChoiceTool value) => new(value);

    public static implicit operator BetaToolChoice(BetaToolChoiceNone value) => new(value);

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
                "Data did not match any variant of BetaToolChoice"
            );
        }
        this.Switch(
            (auto) => auto.Validate(),
            (any) => any.Validate(),
            (tool) => tool.Validate(),
            (none) => none.Validate()
        );
    }

    public virtual bool Equals(BetaToolChoice? other) =>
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
            BetaToolChoiceAuto _ => 0,
            BetaToolChoiceAny _ => 1,
            BetaToolChoiceTool _ => 2,
            BetaToolChoiceNone _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaToolChoiceConverter : JsonConverter<BetaToolChoice>
{
    public override BetaToolChoice? Read(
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
            case "auto":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolChoiceAuto>(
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
            case "any":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolChoiceAny>(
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
            case "tool":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolChoiceTool>(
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
            case "none":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaToolChoiceNone>(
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
                return new BetaToolChoice(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaToolChoice value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaToolChoiceTypeConverter))]
public enum BetaToolChoiceType
{
    Auto = 0,
    Any = 1,
    Tool = 2,
    None = 3,
}

sealed class BetaToolChoiceTypeConverter : JsonConverter<BetaToolChoiceType>
{
    public override BetaToolChoiceType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "auto" => BetaToolChoiceType.Auto,
            "any" => BetaToolChoiceType.Any,
            "tool" => BetaToolChoiceType.Tool,
            "none" => BetaToolChoiceType.None,
            _ => (BetaToolChoiceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaToolChoiceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaToolChoiceType.Auto => "auto",
                BetaToolChoiceType.Any => "any",
                BetaToolChoiceType.Tool => "tool",
                BetaToolChoiceType.None => "none",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
